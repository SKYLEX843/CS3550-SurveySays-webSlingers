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
    /// Handles creating, listing, editing, submitting, and deleting a
    /// user's own survey questions. A user can never read or modify
    /// another user's questions through this controller, and cannot
    /// modify a question that has already been approved.
    /// </summary>
    [Authorize(Roles = RoleNames.User)]
    public class QuestionsController : Controller
    {
        private readonly ApplicationDbContext db;

        public QuestionsController(ApplicationDbContext db)
        {
            this.db = db;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        /// <summary>
        /// Lists all of the signed-in user's own questions, of any status,
        /// so they can see which are drafts, pending approval, approved,
        /// or rejected.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Question> questions = await db.Questions
                .AsNoTracking()
                .Where(q => q.AuthorId == CurrentUserId)
                .OrderByDescending(q => q.UpdatedAtUtc)
                .ToListAsync();

            return View(questions);
        }

        /// <summary>
        /// Displays the form for creating a brand-new question.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            return View(new QuestionViewModel());
        }

        /// <summary>
        /// Processes a newly submitted question, saving it as a Draft
        /// owned by the signed-in user.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(QuestionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            DateTime now = DateTime.UtcNow;

            var question = new Question
            {
                Prompt = model.Prompt,
                AuthorId = CurrentUserId,
                Status = QuestionStatus.Draft,
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
            };

            db.Questions.Add(question);
            await db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Displays the edit form for one of the signed-in user's own
        /// questions, as long as it has not yet been approved.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Question? question = await db.Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(q =>
                    q.Id == id &&
                    q.AuthorId == CurrentUserId);

            if (question is null)
            {
                return NotFound();
            }

            if (question.Status == QuestionStatus.Approved)
            {
                return Forbid();
            }

            return View(new QuestionViewModel
            {
                Id = question.Id,
                Prompt = question.Prompt,
            });
        }

        /// <summary>
        /// Processes an edit to one of the signed-in user's own questions,
        /// as long as it has not yet been approved.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(QuestionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Question? question = await db.Questions
                .FirstOrDefaultAsync(q =>
                    q.Id == model.Id &&
                    q.AuthorId == CurrentUserId);

            if (question is null)
            {
                return NotFound();
            }

            if (question.Status == QuestionStatus.Approved)
            {
                return Forbid();
            }

            question.Prompt = model.Prompt;
            question.UpdatedAtUtc = DateTime.UtcNow;

            await db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Submits one of the signed-in user's own Draft questions for
        /// admin review, moving it to PendingApproval.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int id)
        {
            Question? question = await db.Questions
                .FirstOrDefaultAsync(q =>
                    q.Id == id &&
                    q.AuthorId == CurrentUserId);

            if (question is null)
            {
                return NotFound();
            }

            if (question.Status != QuestionStatus.Draft)
            {
                return Forbid();
            }

            question.Status = QuestionStatus.PendingApproval;
            question.UpdatedAtUtc = DateTime.UtcNow;

            await db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Deletes one of the signed-in user's own questions, but only
        /// while it remains in Draft state.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            Question? question = await db.Questions
                .FirstOrDefaultAsync(q =>
                    q.Id == id &&
                    q.AuthorId == CurrentUserId);

            if (question is null)
            {
                return NotFound();
            }

            if (question.Status != QuestionStatus.Draft)
            {
                return Forbid();
            }

            db.Questions.Remove(question);
            await db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}