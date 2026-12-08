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
    /// NEW (A10): administrator tools for Survey Feud. Shows the active
    /// round and the questions that could be activated, and turns rounds on
    /// and off. The eligibility rules live in FeudService; this controller
    /// checks them again on every POST, so a hand-crafted request cannot
    /// activate an ineligible question.
    /// </summary>
    [Authorize(Roles = RoleNames.Admin)]
    public class FeudAdminController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly FeudService feud;

        public FeudAdminController(ApplicationDbContext db, FeudService feud)
        {
            this.db = db;
            this.feud = feud;
        }

        // ---------------------------------------------------------------
        // Index: the active round and the eligible questions
        // ---------------------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new FeudAdminIndexViewModel();

            Question? active = await db.Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(q => q.IsFeudActive);

            if (active is not null)
            {
                model.ActiveQuestionId = active.Id;
                model.ActivePrompt = active.Prompt;
                model.ActiveBoard = ToAnswerViewModels(await feud.GetBoardAsync(active.Id));

                FeudRoundStats stats = await feud.GetRoundStatsAsync(active.Id);
                model.GamesStarted = stats.Started;
                model.GamesFinished = stats.Finished;
                model.AverageScore = stats.AverageScore;
            }

            model.EligibleQuestions = (await feud.GetEligibleQuestionsAsync())
                .Select(c => new FeudEligibleQuestionViewModel
                {
                    Id = c.QuestionId,
                    Prompt = c.Prompt,
                    Answers = ToAnswerViewModels(c.Board),
                })
                .ToList();

            return View(model);
        }

        // ---------------------------------------------------------------
        // Activate / Deactivate
        // ---------------------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            // Never trust the button: check the rules again on the server.
            if (!await feud.CanActivateAsync(id))
            {
                TempData["ErrorMessage"] =
                    "That question cannot be activated. It must be approved, " +
                    "not already the active round, and have at least " +
                    $"{FeudService.MinimumAnswers} answers with {PrivacyRules.MinimumGroupSize} or more responses each.";
                return RedirectToAction(nameof(Index));
            }

            Question question = await db.Questions.FirstAsync(q => q.Id == id);

            try
            {
                // Same pattern as the Ordering Game: inside one transaction,
                // first switch off any current round and save, then switch
                // the new one on and save. Two saves keep the "only one
                // active question" index happy at every moment.
                await using var transaction = await db.Database.BeginTransactionAsync();

                List<Question> current = await db.Questions
                    .Where(q => q.IsFeudActive)
                    .ToListAsync();

                foreach (Question old in current)
                {
                    old.IsFeudActive = false;
                }

                await db.SaveChangesAsync();

                question.IsFeudActive = true;
                question.FeudActivatedAtUtc = DateTime.UtcNow; // most recent activation

                await db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "The question could not be activated. Please try again.";
                return RedirectToAction(nameof(Index));
            }

            TempData["StatusMessage"] = $"\"{question.Prompt}\" is now the active Feud round.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate()
        {
            List<Question> current = await db.Questions
                .Where(q => q.IsFeudActive)
                .ToListAsync();

            foreach (Question question in current)
            {
                question.IsFeudActive = false;
            }

            await db.SaveChangesAsync();

            TempData["StatusMessage"] = current.Count > 0
                ? "The Feud round was turned off. Players now see that no round is active."
                : "No Feud round was active.";

            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        private static List<FeudAdminAnswerViewModel> ToAnswerViewModels(List<RankedCategory> board) =>
            board
                .Select((c, index) => new FeudAdminAnswerViewModel
                {
                    Rank = index + 1,
                    Name = c.Name,
                    ResponseCount = c.ResponseCount,
                })
                .ToList();
    }
}
