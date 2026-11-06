// Daniel Endara Guarderas
// Prameswara Wardhana

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using SurveySays.Data;
using SurveySays.Models.Categorization;
using SurveySays.Models.DbModels;
using SurveySays.Models.ViewModels;
using SurveySays.Services;

// Controller has a property named Response, so alias the entity.
using ResponseEntity = SurveySays.Models.DbModels.Response;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Administrator dashboard for grouping free-text responses into
    /// canonical categories with the help of an AI service.
    ///
    /// Flow: Categorize (ask the AI) -> proposal stored in the memory cache ->
    /// Approve page (review) -> Accept (only now are rows written to the
    /// database) or Reject (the proposal is discarded).
    /// </summary>
    [Authorize(Roles = RoleNames.Admin)]
    public class CategorizationController : Controller
    {
        private static readonly TimeSpan ProposalLifetime = TimeSpan.FromMinutes(20);

        private readonly ApplicationDbContext db;
        private readonly IAiCategorizationService ai;
        private readonly IMemoryCache cache;
        private readonly GroqOptions groq;

        public CategorizationController(
            ApplicationDbContext db,
            IAiCategorizationService ai,
            IMemoryCache cache,
            IOptions<GroqOptions> groq)
        {
            this.db = db;
            this.ai = ai;
            this.cache = cache;
            this.groq = groq.Value;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private static string CacheKey(string proposalId) =>
            $"categorization:{proposalId}";

        // ---------------------------------------------------------------
        // Dashboard
        // ---------------------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var rows = await db.Questions
                .AsNoTracking()
                .Where(q => q.Status == QuestionStatus.Approved)
                .OrderBy(q => q.Id)
                .Select(q => new CategorizationQuestionSummaryViewModel
                {
                    QuestionId = q.Id,
                    Prompt = q.Prompt,
                    ResponseCount = db.Responses.Count(r => r.QuestionId == q.Id),
                    CategoryCount = db.CanonicalCategories.Count(c => c.QuestionId == q.Id),
                    CategorizedCount = db.ResponseCategoryAssignments
                        .Count(a => a.Response!.QuestionId == q.Id),
                })
                .ToListAsync();

            return View(rows);
        }

        // ---------------------------------------------------------------
        // Categorize: show the question, then ask the AI
        // ---------------------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> Categorize(int id)
        {
            CategorizeViewModel? model = await BuildCategorizeViewModelAsync(id);

            if (model is null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Categorize(int id, CategorizeInputModel input)
        {
            Question? question = await db.Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(q => q.Id == id && q.Status == QuestionStatus.Approved);

            if (question is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                CategorizeViewModel? invalid = await BuildCategorizeViewModelAsync(id);
                if (invalid is null)
                {
                    return NotFound();
                }

                invalid.AdminInstructions = input.AdminInstructions;
                return View(invalid);
            }

            // Only the uncategorized responses are sent, oldest first, capped
            // at one batch. Already-categorized answers are skipped to save
            // tokens; the existing category names are sent so the AI reuses them.
            List<ResponseEntity> toSend = await db.Responses
                .AsNoTracking()
                .Where(r => r.QuestionId == id && r.Assignment == null)
                .OrderBy(r => r.Id)
                .Take(groq.MaxResponsesPerRequest)
                .ToListAsync();

            if (toSend.Count == 0)
            {
                TempData["ErrorMessage"] = "There are no uncategorized responses for that question.";
                return RedirectToAction(nameof(Index));
            }

            List<CanonicalCategory> existing = await db.CanonicalCategories
                .AsNoTracking()
                .Where(c => c.QuestionId == id)
                .OrderBy(c => c.Name)
                .ToListAsync();

            string? instructions = string.IsNullOrWhiteSpace(input.AdminInstructions)
                ? null
                : input.AdminInstructions.Trim();

            var request = new AiCategorizationRequest(
                question.Prompt,
                existing.Select(c => c.Name).ToList(),
                toSend.Select(r => new AiResponseItem(r.Id, r.AnswerText)).ToList(),
                instructions);

            AiCategorizationResult result =
                await ai.CategorizeAsync(request, HttpContext.RequestAborted);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
                return RedirectToAction(nameof(Categorize), new { id });
            }

            // The AI's output is untrusted; the builder validates it.
            CategorizationProposal proposal = CategorizationProposalBuilder.Build(
                result,
                id,
                CurrentUserId,
                toSend.ToDictionary(r => r.Id, r => r.AnswerText),
                existing);

            if (proposal.Categories.Count == 0)
            {
                TempData["ErrorMessage"] =
                    "The AI did not return any usable categories. Please try again.";
                return RedirectToAction(nameof(Categorize), new { id });
            }

            // Nothing is saved to the database yet. The proposal waits in
            // memory for 20 minutes, then disappears on its own.
            cache.Set(CacheKey(proposal.ProposalId), proposal, ProposalLifetime);

            return RedirectToAction(nameof(Approve), new { proposalId = proposal.ProposalId });
        }

        // ---------------------------------------------------------------
        // Approve: review the proposal
        // ---------------------------------------------------------------

        [HttpGet]
        public IActionResult Approve(string proposalId)
        {
            CategorizationProposal? proposal = FindProposal(proposalId);

            if (proposal is null)
            {
                return ProposalGone();
            }

            return View(BuildApproveViewModel(proposal));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(string proposalId)
        {
            CategorizationProposal? proposal = FindProposal(proposalId);

            if (proposal is null)
            {
                return ProposalGone();
            }

            // Revalidate everything against the database as it is NOW; it may
            // have changed since the proposal was made (another admin, a reset).
            bool questionApproved = await db.Questions.AnyAsync(q =>
                q.Id == proposal.QuestionId && q.Status == QuestionStatus.Approved);

            if (!questionApproved)
            {
                return Invalidated(proposalId, "That question is no longer available.");
            }

            List<int> responseIds = proposal.Categories
                .SelectMany(c => c.Responses.Select(r => r.ResponseId))
                .ToList();

            // Every response must belong to this question and still be uncategorized.
            List<int> valid = await db.Responses
                .Where(r => responseIds.Contains(r.Id) &&
                            r.QuestionId == proposal.QuestionId &&
                            r.Assignment == null)
                .Select(r => r.Id)
                .ToListAsync();

            if (valid.Count != responseIds.Count)
            {
                return Invalidated(proposalId,
                    "Some responses changed or were categorized since this proposal was made. " +
                    "Nothing was saved. Please ask the AI again.");
            }

            // Existing categories must still exist and belong to this question.
            List<int> existingIds = proposal.Categories
                .Where(c => c.ExistingCategoryId.HasValue)
                .Select(c => c.ExistingCategoryId!.Value)
                .ToList();

            Dictionary<int, CanonicalCategory> existingCategories = await db.CanonicalCategories
                .Where(c => c.QuestionId == proposal.QuestionId && existingIds.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id);

            if (existingCategories.Count != existingIds.Distinct().Count())
            {
                return Invalidated(proposalId,
                    "A category in this proposal no longer exists. Nothing was saved.");
            }

            // A "new" name could have been created in the meantime; reuse it.
            List<string> newNames = proposal.Categories
                .Where(c => !c.IsExisting)
                .Select(c => c.Name)
                .ToList();

            List<CanonicalCategory> sameNameNow = await db.CanonicalCategories
                .Where(c => c.QuestionId == proposal.QuestionId && newNames.Contains(c.Name))
                .ToListAsync();

            var now = DateTime.UtcNow;

            foreach (ProposedCategory proposed in proposal.Categories)
            {
                CanonicalCategory category;

                if (proposed.ExistingCategoryId.HasValue)
                {
                    category = existingCategories[proposed.ExistingCategoryId.Value];
                }
                else
                {
                    category = sameNameNow.FirstOrDefault(c =>
                                   string.Equals(c.Name, proposed.Name, StringComparison.OrdinalIgnoreCase))
                               ?? new CanonicalCategory
                               {
                                   QuestionId = proposal.QuestionId,
                                   Name = proposed.Name,
                                   CreatedAtUtc = now,
                               };
                }

                foreach (ProposedResponse response in proposed.Responses)
                {
                    db.ResponseCategoryAssignments.Add(new ResponseCategoryAssignment
                    {
                        ResponseId = response.ResponseId,
                        CanonicalCategory = category,
                        AssignedAtUtc = now,
                    });
                }
            }

            try
            {
                // One SaveChanges is one transaction: all or nothing.
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Invalidated(proposalId,
                    "The changes could not be saved because the data changed. Nothing was saved.");
            }

            cache.Remove(CacheKey(proposalId));

            TempData["StatusMessage"] =
                $"Saved {responseIds.Count} categorized response(s).";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reject(string proposalId)
        {
            CategorizationProposal? proposal = FindProposal(proposalId);

            if (proposal is not null)
            {
                cache.Remove(CacheKey(proposalId));
                TempData["StatusMessage"] = "The proposal was discarded. Nothing was changed.";
                return RedirectToAction(nameof(Categorize), new { id = proposal.QuestionId });
            }

            return ProposalGone();
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        /// <summary>
        /// Returns the proposal only if it is still in the cache AND belongs to
        /// the signed-in administrator. A missing entry is normal (it expires).
        /// </summary>
        private CategorizationProposal? FindProposal(string? proposalId)
        {
            if (string.IsNullOrWhiteSpace(proposalId))
            {
                return null;
            }

            if (!cache.TryGetValue(CacheKey(proposalId), out CategorizationProposal? proposal) ||
                proposal is null)
            {
                return null;
            }

            return proposal.AdminId == CurrentUserId ? proposal : null;
        }

        private IActionResult ProposalGone()
        {
            TempData["ErrorMessage"] =
                "That proposal has expired or does not exist. Please ask the AI again.";
            return RedirectToAction(nameof(Index));
        }

        private IActionResult Invalidated(string proposalId, string message)
        {
            cache.Remove(CacheKey(proposalId));
            TempData["ErrorMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        private async Task<CategorizeViewModel?> BuildCategorizeViewModelAsync(int questionId)
        {
            Question? question = await db.Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(q => q.Id == questionId && q.Status == QuestionStatus.Approved);

            if (question is null)
            {
                return null;
            }

            return new CategorizeViewModel
            {
                QuestionId = question.Id,
                Prompt = question.Prompt,
                MaxPerRequest = groq.MaxResponsesPerRequest,
                ExistingCategories = await db.CanonicalCategories
                    .AsNoTracking()
                    .Where(c => c.QuestionId == questionId)
                    .OrderBy(c => c.Name)
                    .Select(c => c.Name)
                    .ToListAsync(),
                UncategorizedResponses = await db.Responses
                    .AsNoTracking()
                    .Where(r => r.QuestionId == questionId && r.Assignment == null)
                    .OrderBy(r => r.Id)
                    .Select(r => new UncategorizedResponseViewModel
                    {
                        Id = r.Id,
                        AnswerText = r.AnswerText,
                    })
                    .ToListAsync(),
            };
        }

        private ApproveViewModel BuildApproveViewModel(CategorizationProposal proposal)
        {
            string prompt = db.Questions
                .AsNoTracking()
                .Where(q => q.Id == proposal.QuestionId)
                .Select(q => q.Prompt)
                .FirstOrDefault() ?? string.Empty;

            return new ApproveViewModel
            {
                ProposalId = proposal.ProposalId,
                QuestionId = proposal.QuestionId,
                Prompt = prompt,
                Warnings = proposal.Warnings,
                Categories = proposal.Categories
                    .Select(c => new ProposedCategoryViewModel
                    {
                        Name = c.Name,
                        IsExisting = c.IsExisting,
                        Responses = c.Responses
                            .Select(r => new ProposedResponseViewModel
                            {
                                ResponseId = r.ResponseId,
                                AnswerText = r.AnswerText,
                            })
                            .ToList(),
                    })
                    .ToList(),
            };
        }
    }
}
