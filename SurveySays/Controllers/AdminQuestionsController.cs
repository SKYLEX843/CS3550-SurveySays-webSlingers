// Daniel Endara Guarderas
// Prameswara Wardhana

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;
using SurveySays.Models.DbModels;
using SurveySays.Models.ViewModels;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Allows administrators to view every question in the system
    /// regardless of author, and to approve or reject individual
    /// questions. All actions here are restricted to the admin role; the
    /// approval state is controlled entirely server-side.
    /// </summary>
    [Authorize(Roles = RoleNames.Admin)]
    public class AdminQuestionsController : Controller
    {
        private readonly ApplicationDbContext db;

        public AdminQuestionsController(ApplicationDbContext db)
        {
            this.db = db;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        /// <summary>
        /// Lists every question in the system, along with who proposed it
        /// and its current approval status.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Question> questions = await db.Questions
                .AsNoTracking()
                .Include(q => q.Author)
                .OrderBy(q => q.Status)
                .ThenByDescending(q => q.UpdatedAtUtc)
                .ToListAsync();

            return View(questions);
        }

        /// <summary>
        /// Displays the review form for a single question, regardless of
        /// who proposed it or its current status.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Question? question = await db.Questions
                .AsNoTracking()
                .Include(q => q.Author)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question is null)
            {
                return NotFound();
            }

            ViewData["AuthorEmail"] =
                question.Author?.Email ?? "Unknown";

            return View(new QuestionReviewViewModel
            {
                Id = question.Id,
                Prompt = question.Prompt,
                Status = question.Status,
                RejectionReason = question.RejectionReason,
                RejectionNote = question.RejectionNote,
            });
        }

        /// <summary>
        /// Processes an administrator's review of a question: updates its
        /// text and status, and records who reviewed it and when whenever
        /// the status becomes Approved or Rejected.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            QuestionReviewViewModel model)
        {
            if (model.Status == QuestionStatus.Rejected &&
                model.RejectionReason is null)
            {
                ModelState.AddModelError(
                    nameof(model.RejectionReason),
                    "Please select a rejection reason.");
            }

            if (!ModelState.IsValid)
            {
                Question? forRedisplay = await db.Questions
                    .AsNoTracking()
                    .Include(q => q.Author)
                    .FirstOrDefaultAsync(q => q.Id == model.Id);

                ViewData["AuthorEmail"] =
                    forRedisplay?.Author?.Email ?? "Unknown";

                return View(model);
            }

            Question? question = await db.Questions
                .FirstOrDefaultAsync(q => q.Id == model.Id);

            if (question is null)
            {
                return NotFound();
            }

            question.Prompt = model.Prompt;
            question.Status = model.Status;
            question.RejectionReason =
                model.Status == QuestionStatus.Rejected
                    ? model.RejectionReason
                    : null;
            question.RejectionNote =
                model.Status == QuestionStatus.Rejected
                    ? model.RejectionNote
                    : null;
            question.UpdatedAtUtc = DateTime.UtcNow;

            if (model.Status is QuestionStatus.Approved
                or QuestionStatus.Rejected)
            {
                question.ReviewerId = CurrentUserId;
                question.ReviewedAtUtc = DateTime.UtcNow;
            }
            else
            {
                question.ReviewerId = null;
                question.ReviewedAtUtc = null;
            }

            await db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}