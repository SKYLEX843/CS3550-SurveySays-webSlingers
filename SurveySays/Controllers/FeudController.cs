// Daniel Endara Guarderas
// Prameswara Wardhana

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveySays.Models.ViewModels;
using SurveySays.Services;

namespace SurveySays.Controllers
{
    /// <summary>
    /// NEW (A10): the player-facing Survey Feud page. Like the Ordering Game,
    /// any signed-in user can play. This controller has no game rules: it
    /// asks FeudService for the player's state, passes guesses to it, and
    /// turns the answers into a view model. It works with JavaScript off:
    /// each guess is a normal form POST followed by a redirect.
    /// </summary>
    [Authorize]
    public class FeudController : Controller
    {
        private readonly FeudService feud;

        public FeudController(FeudService feud)
        {
            this.feud = feud;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // ---------------------------------------------------------------
        // Index: the board, the finished game, or "no round right now"
        // ---------------------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            FeudStateDto? state = await feud.GetPlayerStateAsync(CurrentUserId);

            if (state is null)
            {
                return View(new FeudIndexViewModel { State = FeudPageState.Unavailable });
            }

            return View(ToViewModel(state));
        }

        // ---------------------------------------------------------------
        // Guess: hand the guess to the service, then redirect (PRG)
        // ---------------------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guess(FeudGuessInputModel input)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "That guess was not valid.";
                return RedirectToAction(nameof(Index));
            }

            // The service checks that QuestionId is the active round; any
            // other ID is ignored and reported as "not active".
            FeudGuessResult result = await feud.SubmitGuessAsync(
                CurrentUserId, input.QuestionId, input.Guess);

            bool normalPlay = result.Outcome is FeudGuessOutcome.Revealed
                or FeudGuessOutcome.Duplicate
                or FeudGuessOutcome.Strike;

            TempData[normalPlay ? "StatusMessage" : "ErrorMessage"] = result.Message;

            // NEW (A10, step 9): the alert style for a normal result, so a
            // strike is not shown in a green "success" box.
            if (normalPlay)
            {
                TempData["MessageKind"] = result.Outcome switch
                {
                    FeudGuessOutcome.Revealed => "success",
                    FeudGuessOutcome.Strike => "warning",
                    _ => "secondary", // Duplicate
                };
            }

            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        /// <summary>
        /// Copies the service's state into the view model. One slot per
        /// board answer; a slot gets a name and points only if the service
        /// included it in Revealed.
        /// </summary>
        private static FeudIndexViewModel ToViewModel(FeudStateDto state)
        {
            var revealedByRank = state.Revealed.ToDictionary(r => r.Rank);

            var slots = new List<FeudSlotViewModel>();

            for (int rank = 1; rank <= state.SlotCount; rank++)
            {
                if (revealedByRank.TryGetValue(rank, out FeudRevealedAnswer? answer))
                {
                    slots.Add(new FeudSlotViewModel
                    {
                        Rank = rank,
                        IsRevealed = true,
                        Name = answer.Name,
                        Points = answer.Points,
                        FoundByYou = answer.FoundByYou,
                    });
                }
                else
                {
                    slots.Add(new FeudSlotViewModel { Rank = rank });
                }
            }

            return new FeudIndexViewModel
            {
                State = state.IsComplete ? FeudPageState.Finished : FeudPageState.Play,
                QuestionId = state.QuestionId,
                Prompt = state.Prompt,
                Slots = slots,
                Strikes = state.Strikes,
                MaxStrikes = state.MaxStrikes,
                Score = state.Score,
                Guesses = state.Guesses
                    .Select(g => new FeudGuessHistoryViewModel { Text = g.Text, Result = g.Result })
                    .ToList(),
            };
        }
    }
}
