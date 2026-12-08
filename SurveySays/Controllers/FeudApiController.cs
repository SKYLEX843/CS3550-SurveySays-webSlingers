// Daniel Endara Guarderas
// Prameswara Wardhana

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveySays.Models.Api;
using SurveySays.Services;

namespace SurveySays.Controllers
{
    /// <summary>
    /// NEW (A10): the one Survey Feud JSON endpoint, used by the page's
    /// JavaScript to send a guess without reloading.
    ///
    /// - [ApiController] marks this as an API endpoint. Since .NET 10,
    ///   cookie sign-in answers API endpoints with 401/403 instead of a
    ///   redirect to the login page (the A9 API relies on the same rule).
    /// - [Authorize] matches the MVC game: any signed-in user can play.
    /// - [ValidateAntiForgeryToken] blocks cross-site requests. The browser
    ///   sends the page's token in the RequestVerificationToken header.
    /// - All rules live in FeudService; this controller only translates the
    ///   outcome into an HTTP status code.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/feud")]
    public class FeudApiController : ControllerBase
    {
        private readonly FeudService feud;

        public FeudApiController(FeudService feud)
        {
            this.feud = feud;
        }

        /// <summary>
        /// Submits one guess for the active Feud round and returns the
        /// player's updated board.
        /// </summary>
        /// <response code="200">The guess was processed (revealed, duplicate, or strike).</response>
        /// <response code="400">Empty, too long, or unreadable guess, or a missing or invalid anti-forgery token.</response>
        /// <response code="401">Not signed in.</response>
        /// <response code="404">No active round, or questionId is not the active question.</response>
        /// <response code="409">The player has already finished this round.</response>
        [HttpPost("guesses")]
        [ValidateAntiForgeryToken]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(FeudGuessResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(FeudGuessResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(FeudGuessResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(FeudGuessResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<FeudGuessResponse>> PostGuess(FeudGuessRequest request)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            FeudGuessResult result = await feud.SubmitGuessAsync(userId, request.QuestionId, request.Guess);
            FeudGuessResponse body = FeudGuessResponse.From(result);

            return result.Outcome switch
            {
                FeudGuessOutcome.Invalid => BadRequest(body),
                FeudGuessOutcome.NotActive => NotFound(body),
                FeudGuessOutcome.AlreadyFinished => Conflict(body),
                _ => Ok(body), // Revealed, Duplicate, Strike
            };
        }
    }
}
