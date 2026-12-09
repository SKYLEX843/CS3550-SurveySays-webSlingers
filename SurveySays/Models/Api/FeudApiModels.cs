// Daniel Endara Guarderas
// Prameswara Wardhana

using SurveySays.Services;

namespace SurveySays.Models.Api
{
    // NEW (A10): request and response shapes for POST /api/v1/feud/guesses.
    // They are separate from the view models and from the service's own
    // types, so the JSON contract only changes when we change it here.

    /// <summary>
    /// The JSON body the browser sends: { "questionId": 7, "guess": "sunscreen" }.
    /// There are no validation attributes on purpose: FeudService checks the
    /// guess (1 to 100 characters, not only symbols) and the question, so
    /// every 400 has the same JSON shape as every other answer.
    /// </summary>
    public class FeudGuessRequest
    {
        public int QuestionId { get; set; }

        public string? Guess { get; set; }
    }

    /// <summary>One board answer the player may see (found, or shown at game over).</summary>
    public class FeudRevealedAnswerResponse
    {
        public int Rank { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Points { get; set; }

        public bool FoundByYou { get; set; }
    }

    /// <summary>
    /// What the API returns for every guess. It carries only this player's
    /// own state: no user IDs, response texts, other players' guesses,
    /// totals, or names of hidden answers (the service never includes them).
    /// </summary>
    public class FeudGuessResponse
    {
        /// <summary>revealed, duplicate, strike, notActive, alreadyFinished, or invalid.</summary>
        public string Outcome { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        /// <summary>Null when no round is active.</summary>
        public int? QuestionId { get; set; }

        public int SlotCount { get; set; }

        public List<FeudRevealedAnswerResponse> Revealed { get; set; } = new();

        public int Strikes { get; set; }

        public int MaxStrikes { get; set; } = FeudService.MaxStrikes;

        public int Score { get; set; }

        public bool IsComplete { get; set; }

        /// <summary>Builds the response from the service result. The guess history is left out.</summary>
        public static FeudGuessResponse From(FeudGuessResult result)
        {
            string outcome = result.Outcome.ToString();

            var response = new FeudGuessResponse
            {
                // "AlreadyFinished" -> "alreadyFinished", to match JSON camelCase.
                Outcome = char.ToLowerInvariant(outcome[0]) + outcome[1..],
                Message = result.Message,
            };

            FeudStateDto? state = result.State;

            if (state is not null)
            {
                response.QuestionId = state.QuestionId;
                response.SlotCount = state.SlotCount;
                response.Strikes = state.Strikes;
                response.MaxStrikes = state.MaxStrikes;
                response.Score = state.Score;
                response.IsComplete = state.IsComplete;
                response.Revealed = state.Revealed
                    .Select(r => new FeudRevealedAnswerResponse
                    {
                        Rank = r.Rank,
                        Name = r.Name,
                        Points = r.Points,
                        FoundByYou = r.FoundByYou,
                    })
                    .ToList();
            }

            return response;
        }
    }
}
