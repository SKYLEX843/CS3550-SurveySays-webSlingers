// Daniel Endara Guarderas
// Prameswara Wardhana

using System.Security.Claims;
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
    /// The player-facing Ordering Game. A signed-in user ranks the five most
    /// popular answer categories for the active question. The browser only
    /// sends back the order the player chose; the server decides whether the
    /// game is active, whether the player may still play, whether the five
    /// IDs are legitimate, and what the score is.
    /// </summary>
    [Authorize]
    public class OrderingGameController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly OrderingGameService game;

        public OrderingGameController(ApplicationDbContext db, OrderingGameService game)
        {
            this.db = db;
            this.game = game;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // ---------------------------------------------------------------
        // Index: the board, the player's result, or "no active game"
        // ---------------------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            Question? active = await db.Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(q => q.IsOrderingGameActive &&
                                          q.Status == QuestionStatus.Approved);

            if (active is null)
            {
                return View(new OrderingGameIndexViewModel
                {
                    State = OrderingGameState.Unavailable
                });
            }

            string userId = CurrentUserId;

            GameAttempt? attempt = await db.GameAttempts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.QuestionId == active.Id &&
                                          a.PlayerId == userId);

            if (attempt is not null)
            {
                return View(await BuildPlayedViewModelAsync(active, attempt));
            }

            List<RankedCategory> top = await game.GetTopCategoriesAsync(active.Id);

            if (top.Count < OrderingGameService.CategoriesPerGame)
            {
                return View(new OrderingGameIndexViewModel
                {
                    State = OrderingGameState.Unavailable
                });
            }

            return View(new OrderingGameIndexViewModel
            {
                State = OrderingGameState.Play,
                QuestionId = active.Id,
                Prompt = active.Prompt,
                Categories = OrderingGameService.ShuffleForBoard(top)
                    .Select(c => new OrderingGameCategoryViewModel
                    {
                        Id = c.CategoryId,
                        Name = c.Name,
                    })
                    .ToList(),
            });
        }

        // ---------------------------------------------------------------
        // Submit: validate on the server, score, save once
        // ---------------------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(OrderingGameSubmitModel input)
        {
            string userId = CurrentUserId;

            // The question must be the one that is active right now.
            Question? active = await db.Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(q => q.Id == input.QuestionId &&
                                          q.IsOrderingGameActive &&
                                          q.Status == QuestionStatus.Approved);

            if (active is null)
            {
                TempData["ErrorMessage"] = "That game is not active anymore.";
                return RedirectToAction(nameof(Index));
            }

            // One attempt per player and question.
            if (await HasPlayedAsync(active.Id, userId))
            {
                TempData["ErrorMessage"] = "You have already played this question.";
                return RedirectToAction(nameof(Index));
            }

            // The correct ranking is computed here, never trusted from the browser.
            List<RankedCategory> top = await game.GetTopCategoriesAsync(active.Id);
            int[] correct = top.Select(c => c.CategoryId).ToArray();

            if (top.Count < OrderingGameService.CategoriesPerGame ||
                !OrderingGameService.IsValidSubmission(input.OrderedCategoryIds, correct))
            {
                TempData["ErrorMessage"] =
                    "That submission was not valid. Please reorder the five categories and try again.";
                return RedirectToAction(nameof(Index));
            }

            int[] ordered = input.OrderedCategoryIds!;

            db.GameAttempts.Add(new GameAttempt
            {
                PlayerId = userId,
                QuestionId = active.Id,
                OrderedCategoryIds = ordered,
                CorrectCategoryIds = correct,
                Score = OrderingGameService.Score(ordered, correct),
                CompletedAtUtc = DateTime.UtcNow,
            });

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // The unique (PlayerId, QuestionId) index caught a double submit.
                TempData["ErrorMessage"] = "You have already played this question.";
                return RedirectToAction(nameof(Index));
            }

            TempData["StatusMessage"] = "Your answer was submitted. Here is how you did.";
            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------------
        // Leaderboard: all-time totals
        // ---------------------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> Leaderboard()
        {
            var totals = await db.GameAttempts
                .AsNoTracking()
                .GroupBy(a => a.PlayerId)
                .Select(g => new
                {
                    PlayerId = g.Key,
                    Total = g.Sum(a => a.Score),
                    Games = g.Count(),
                    Perfect = g.Count(a => a.Score == OrderingGameService.CategoriesPerGame),
                })
                .ToListAsync();

            List<string> playerIds = totals.Select(t => t.PlayerId).ToList();

            Dictionary<string, string> emails = await db.Users
                .AsNoTracking()
                .Where(u => playerIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.Email ?? "player");

            string currentUserId = CurrentUserId;

            var ordered = totals
                .Select(t => new
                {
                    t.PlayerId,
                    t.Total,
                    t.Games,
                    t.Perfect,
                    Name = DisplayName(emails.GetValueOrDefault(t.PlayerId)),
                })
                .OrderByDescending(t => t.Total)
                .ThenByDescending(t => t.Perfect)
                .ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
                .Take(25)
                .ToList();

            var rows = new List<LeaderboardRowViewModel>();

            for (int i = 0; i < ordered.Count; i++)
            {
                var current = ordered[i];

                // Players with the same total and perfect games share a rank.
                int rank = i + 1;
                if (i > 0 &&
                    current.Total == ordered[i - 1].Total &&
                    current.Perfect == ordered[i - 1].Perfect)
                {
                    rank = rows[i - 1].Rank;
                }

                rows.Add(new LeaderboardRowViewModel
                {
                    Rank = rank,
                    Player = current.Name,
                    TotalScore = current.Total,
                    GamesPlayed = current.Games,
                    PerfectGames = current.Perfect,
                    IsCurrentUser = current.PlayerId == currentUserId,
                });
            }

            return View(rows);
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        private Task<bool> HasPlayedAsync(int questionId, string userId) =>
            db.GameAttempts.AnyAsync(a => a.QuestionId == questionId &&
                                          a.PlayerId == userId);

        /// <summary>Shows the part of an email before the @, so full addresses are not published.</summary>
        private static string DisplayName(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return "player";
            }

            int at = email.IndexOf('@');
            return at > 0 ? email[..at] : email;
        }

        private async Task<OrderingGameIndexViewModel> BuildPlayedViewModelAsync(
            Question question,
            GameAttempt attempt)
        {
            List<int> ids = attempt.OrderedCategoryIds
                .Concat(attempt.CorrectCategoryIds)
                .Distinct()
                .ToList();

            Dictionary<int, string> names = await db.CanonicalCategories
                .AsNoTracking()
                .Where(c => ids.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, c => c.Name);

            var results = new List<OrderingGameResultRowViewModel>();

            for (int i = 0; i < attempt.CorrectCategoryIds.Length; i++)
            {
                int yours = i < attempt.OrderedCategoryIds.Length
                    ? attempt.OrderedCategoryIds[i]
                    : -1;
                int correct = attempt.CorrectCategoryIds[i];

                results.Add(new OrderingGameResultRowViewModel
                {
                    Position = i + 1,
                    YourChoice = names.GetValueOrDefault(yours, "(unknown)"),
                    CorrectChoice = names.GetValueOrDefault(correct, "(unknown)"),
                    IsCorrect = yours == correct,
                });
            }

            return new OrderingGameIndexViewModel
            {
                State = OrderingGameState.Played,
                QuestionId = question.Id,
                Prompt = question.Prompt,
                Results = results,
                Score = attempt.Score,
                CompletedAtUtc = attempt.CompletedAtUtc,
            };
        }
    }
}
