// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;
using SurveySays.Models.DbModels;
using SurveySays.Models.ViewModels;
using SurveySays.Services;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Administrator tools for the Ordering Game: choose which approved
    /// question is the current round, see how many players have played and
    /// how they scored, and turn the round off.
    ///
    /// A question is eligible when it is approved, has never been used
    /// before, and has at least five categories that contain responses.
    /// </summary>
    [Authorize(Roles = RoleNames.Admin)]
    public class OrderingGameAdminController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly OrderingGameService game;

        public OrderingGameAdminController(ApplicationDbContext db, OrderingGameService game)
        {
            this.db = db;
            this.game = game;
        }

        // ---------------------------------------------------------------
        // Dashboard: active round, its statistics, and the question picker
        // ---------------------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new OrderingGameAdminIndexViewModel();

            Question? active = await db.Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(q => q.IsOrderingGameActive);

            if (active is not null)
            {
                model.ActiveQuestionId = active.Id;
                model.ActivePrompt = active.Prompt;

                var attempts = await db.GameAttempts
                    .AsNoTracking()
                    .Where(a => a.QuestionId == active.Id)
                    .Select(a => new { a.PlayerId, a.Score, a.CompletedAtUtc })
                    .ToListAsync();

                List<string> playerIds = attempts.Select(a => a.PlayerId).ToList();

                Dictionary<string, string> emails = await db.Users
                    .AsNoTracking()
                    .Where(u => playerIds.Contains(u.Id))
                    .ToDictionaryAsync(u => u.Id, u => u.Email ?? "player");

                model.PlayerCount = attempts.Count;
                model.AverageScore = attempts.Count == 0
                    ? 0
                    : attempts.Average(a => a.Score);

                foreach (var attempt in attempts)
                {
                    if (attempt.Score >= 0 && attempt.Score < model.ScoreDistribution.Length)
                    {
                        model.ScoreDistribution[attempt.Score]++;
                    }
                }

                model.Players = attempts
                    .OrderByDescending(a => a.Score)
                    .ThenBy(a => a.CompletedAtUtc)
                    .Select(a => new AdminGamePlayerViewModel
                    {
                        Player = emails.GetValueOrDefault(a.PlayerId, "player"),
                        Score = a.Score,
                        CompletedAtUtc = a.CompletedAtUtc,
                    })
                    .ToList();
            }

            model.EligibleQuestions = await db.Questions
                .AsNoTracking()
                .Where(q => q.Status == QuestionStatus.Approved &&
                            q.OrderingGameActivatedAtUtc == null &&
                            db.CanonicalCategories.Count(c =>
                                c.QuestionId == q.Id && c.Assignments.Any())
                                >= OrderingGameService.CategoriesPerGame)
                .OrderBy(q => q.Prompt)
                .Select(q => new EligibleQuestionViewModel
                {
                    Id = q.Id,
                    Prompt = q.Prompt,
                })
                .ToListAsync();

            return View(model);
        }

        // ---------------------------------------------------------------
        // Review: look at a candidate question before making it active
        // ---------------------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> Review(int id)
        {
            Question? question = await FindEligibleQuestionAsync(id, tracking: false);

            if (question is null)
            {
                TempData["ErrorMessage"] =
                    "That question is not available for the Ordering Game.";
                return RedirectToAction(nameof(Index));
            }

            List<RankedCategory> top = await game.GetTopCategoriesAsync(id);

            int totalResponses = await db.Responses.CountAsync(r => r.QuestionId == id);
            int categorized = await db.ResponseCategoryAssignments
                .CountAsync(a => a.Response!.QuestionId == id);

            string? activePrompt = await db.Questions
                .AsNoTracking()
                .Where(q => q.IsOrderingGameActive)
                .Select(q => q.Prompt)
                .FirstOrDefaultAsync();

            return View(new OrderingGameReviewViewModel
            {
                QuestionId = question.Id,
                Prompt = question.Prompt,
                AuthorEmail = question.Author?.Email ?? "(unknown)",
                TotalResponses = totalResponses,
                CategorizedResponses = categorized,
                CurrentlyActivePrompt = activePrompt,
                TopCategories = top
                    .Select((c, index) => new RankedCategoryViewModel
                    {
                        Rank = index + 1,
                        Name = c.Name,
                        ResponseCount = c.ResponseCount,
                    })
                    .ToList(),
            });
        }

        // ---------------------------------------------------------------
        // Activate / Deactivate
        // ---------------------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            Question? question = await FindEligibleQuestionAsync(id, tracking: true);

            if (question is null)
            {
                TempData["ErrorMessage"] =
                    "That question is not available for the Ordering Game.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Two saves inside one transaction: first switch off any
                // current round, then switch the new one on. Doing it in two
                // steps keeps the "only one active question" index happy.
                await using var transaction = await db.Database.BeginTransactionAsync();

                List<Question> current = await db.Questions
                    .Where(q => q.IsOrderingGameActive)
                    .ToListAsync();

                foreach (Question old in current)
                {
                    old.IsOrderingGameActive = false;
                }

                await db.SaveChangesAsync();

                question.IsOrderingGameActive = true;
                question.OrderingGameActivatedAtUtc = DateTime.UtcNow;

                await db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] =
                    "The question could not be activated. Please try again.";
                return RedirectToAction(nameof(Index));
            }

            TempData["StatusMessage"] = "The question is now the active Ordering Game round.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate()
        {
            List<Question> current = await db.Questions
                .Where(q => q.IsOrderingGameActive)
                .ToListAsync();

            foreach (Question question in current)
            {
                question.IsOrderingGameActive = false;
            }

            await db.SaveChangesAsync();

            TempData["StatusMessage"] = current.Count > 0
                ? "The Ordering Game round was turned off. Players now see that no game is active."
                : "No round was active.";

            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        /// <summary>
        /// Returns the question only if it is approved, has never been used,
        /// and still has five categories with responses; otherwise null.
        /// </summary>
        private async Task<Question?> FindEligibleQuestionAsync(int id, bool tracking)
        {
            IQueryable<Question> query = db.Questions.Include(q => q.Author);

            if (!tracking)
            {
                query = query.AsNoTracking();
            }

            Question? question = await query.FirstOrDefaultAsync(q =>
                q.Id == id &&
                q.Status == QuestionStatus.Approved &&
                q.OrderingGameActivatedAtUtc == null);

            if (question is null)
            {
                return null;
            }

            List<RankedCategory> top = await game.GetTopCategoriesAsync(id);

            return top.Count >= OrderingGameService.CategoriesPerGame ? question : null;
        }
    }
}
