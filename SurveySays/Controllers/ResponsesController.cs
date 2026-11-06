// Daniel Endara Guarderas
// Prameswara Wardhana

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;
using SurveySays.Models.DbModels;
using SurveySays.Models.ViewModels;

// Controller has a built-in property named Response (the HTTP response), so
// the Response entity gets an alias to keep the two from being confused.
using ResponseEntity = SurveySays.Models.DbModels.Response;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Lets any signed-in user answer approved survey questions in their own
    /// words. A user can answer each question once; the rule is enforced on
    /// the server (and by a unique database index), not just by hiding links.
    /// </summary>
    [Authorize]
    public class ResponsesController : Controller
    {
        private readonly ApplicationDbContext db;

        public ResponsesController(ApplicationDbContext db)
        {
            this.db = db;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        /// <summary>
        /// Lists approved questions the signed-in user has not answered
        /// yet, plus the answers they have already given.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string userId = CurrentUserId;

            var unanswered = await db.Questions
                .AsNoTracking()
                .Where(q => q.Status == QuestionStatus.Approved &&
                            !db.Responses.Any(r =>
                                r.QuestionId == q.Id && r.UserId == userId))
                .OrderBy(q => q.Id)
                .Select(q => new UnansweredQuestionViewModel
                {
                    QuestionId = q.Id,
                    Prompt = q.Prompt,
                })
                .ToListAsync();

            var answered = await db.Responses
                .AsNoTracking()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => new AnsweredQuestionViewModel
                {
                    Prompt = r.Question!.Prompt,
                    AnswerText = r.AnswerText,
                    CreatedAtUtc = r.CreatedAtUtc,
                })
                .ToListAsync();

            return View(new ResponseIndexViewModel
            {
                Unanswered = unanswered,
                Answered = answered,
            });
        }

        /// <summary>
        /// Shows the answer form for one approved question the user has not
        /// answered yet.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create(int id)
        {
            Question? question = await db.Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(q =>
                    q.Id == id && q.Status == QuestionStatus.Approved);

            if (question is null)
            {
                return NotFound();
            }

            if (await HasAnsweredAsync(id))
            {
                TempData["StatusMessage"] = "You have already answered that question.";
                return RedirectToAction(nameof(Index));
            }

            return View(new ResponseCreateViewModel
            {
                QuestionId = question.Id,
                QuestionPrompt = question.Prompt,
            });
        }

        /// <summary>
        /// Saves the user's answer. The question must be approved, the
        /// answer must be valid, and the user must not have answered this
        /// question before, even if the request was typed by hand.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ResponseCreateViewModel model)
        {
            Question? question = await db.Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(q =>
                    q.Id == model.QuestionId &&
                    q.Status == QuestionStatus.Approved);

            if (question is null)
            {
                return NotFound();
            }

            if (await HasAnsweredAsync(model.QuestionId))
            {
                TempData["StatusMessage"] = "You have already answered that question.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                model.QuestionPrompt = question.Prompt;
                return View(model);
            }

            db.Responses.Add(new ResponseEntity
            {
                QuestionId = question.Id,
                UserId = CurrentUserId,
                AnswerText = model.AnswerText.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
            });

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Two submits at the same moment: the unique index on
                // (UserId, QuestionId) rejected the second one.
                TempData["StatusMessage"] = "You have already answered that question.";
                return RedirectToAction(nameof(Index));
            }

            TempData["StatusMessage"] = "Thanks! Your answer was saved.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> HasAnsweredAsync(int questionId)
        {
            string userId = CurrentUserId;

            return await db.Responses.AnyAsync(r =>
                r.QuestionId == questionId && r.UserId == userId);
        }
    }
}
