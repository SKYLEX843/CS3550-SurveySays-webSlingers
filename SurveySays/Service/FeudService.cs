// Daniel Endara Guarderas
// Prameswara Wardhana

using System.Text;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;
using SurveySays.Models.DbModels;

namespace SurveySays.Services
{
    // NEW (A10): Survey Feud game rules. Controllers (MVC and API) only call
    // this service; they never decide matches, strikes, or scores.

    /// <summary>What happened to one guess.</summary>
    public enum FeudGuessOutcome
    {
        Revealed,        // matched a board answer that was still hidden
        Duplicate,       // matched an answer that was already revealed (no strike)
        Strike,          // matched nothing
        NotActive,       // no active round, or not the active question
        AlreadyFinished, // the player's game for this question is over
        Invalid          // empty or too long; nothing was saved
    }

    /// <summary>
    /// One board answer the player is allowed to see: one they found, or,
    /// once the game is over, any answer. Hidden answers never appear here.
    /// </summary>
    public record FeudRevealedAnswer(int Rank, string Name, int Points, bool FoundByYou);

    /// <summary>One of the player's own guesses, for their guess history.</summary>
    public record FeudGuessLine(string Text, string Result);

    /// <summary>
    /// Everything one player may see about their game. Used by the MVC view
    /// model and returned (minus the guess history) by the JSON API.
    /// </summary>
    public class FeudStateDto
    {
        public int QuestionId { get; set; }

        public string Prompt { get; set; } = string.Empty;

        /// <summary>How many answers are on the board (hidden and revealed).</summary>
        public int SlotCount { get; set; }

        public List<FeudRevealedAnswer> Revealed { get; set; } = new();

        public int Strikes { get; set; }

        public int MaxStrikes { get; set; } = FeudService.MaxStrikes;

        public int Score { get; set; }

        public bool HasStarted { get; set; }

        public bool IsComplete { get; set; }

        public List<FeudGuessLine> Guesses { get; set; } = new();
    }

    /// <summary>The result of SubmitGuessAsync: the outcome, a message, and the new state.</summary>
    public record FeudGuessResult(FeudGuessOutcome Outcome, string Message, FeudStateDto? State);

    /// <summary>A question an admin could activate, with the board it would get (admin only).</summary>
    public record FeudCandidate(int QuestionId, string Prompt, List<RankedCategory> Board);

    /// <summary>How the active round is going: games started, finished, and the average final score.</summary>
    public record FeudRoundStats(int Started, int Finished, double? AverageScore);

    public class FeudService
    {
        /// <summary>The most answers a board can have.</summary>
        public const int MaxAnswers = 8;

        /// <summary>The fewest answers (each of at least MinimumGroupSize) a playable board needs.</summary>
        public const int MinimumAnswers = 3;

        public const int MaxStrikes = 3;

        /// <summary>Safety cap: repeats cost nothing, so a game ends after this many guesses.</summary>
        public const int MaxGuessesPerGame = 25;

        public const int MaxGuessLength = 100;

        private readonly ApplicationDbContext db;
        private readonly OrderingGameService ordering;

        public FeudService(ApplicationDbContext db, OrderingGameService ordering)
        {
            this.db = db;
            this.ordering = ordering;
        }

        // ---------------------------------------------------------------
        // Board
        // ---------------------------------------------------------------

        /// <summary>
        /// The answers for a question's board, best first: the top categories
        /// that have at least MinimumGroupSize responses, up to eight.
        /// Points are the response counts. The A8 ranking is sorted from most
        /// to fewest responses, so dropping the small ones after taking
        /// eight gives the same result as dropping them first.
        /// </summary>
        public async Task<List<RankedCategory>> GetBoardAsync(int questionId)
        {
            List<RankedCategory> top = await ordering.GetTopCategoriesAsync(questionId, MaxAnswers);

            return top
                .Where(c => c.ResponseCount >= PrivacyRules.MinimumGroupSize)
                .ToList();
        }

        /// <summary>A board is playable only with at least three answers.</summary>
        public static bool IsEligible(IReadOnlyList<RankedCategory> board) =>
            board.Count >= MinimumAnswers;

        /// <summary>The approved question that is the active Feud round, or null.</summary>
        public Task<Question?> GetActiveQuestionAsync() =>
            db.Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(q => q.IsFeudActive && q.Status == QuestionStatus.Approved);

        // ---------------------------------------------------------------
        // Admin (step 5)
        // ---------------------------------------------------------------

        /// <summary>
        /// Approved questions, other than the one that is active right now,
        /// whose board has at least three answers, sorted by prompt. A
        /// question used for Feud before may be listed again. Each comes
        /// with its board so the admin can see what players would get.
        /// </summary>
        public async Task<List<FeudCandidate>> GetEligibleQuestionsAsync()
        {
            var candidates = await db.Questions
                .AsNoTracking()
                .Where(q => q.Status == QuestionStatus.Approved && !q.IsFeudActive)
                .OrderBy(q => q.Prompt)
                .Select(q => new { q.Id, q.Prompt })
                .ToListAsync();

            var result = new List<FeudCandidate>();

            // One board query per question. Fine for a classroom-sized list.
            foreach (var q in candidates)
            {
                List<RankedCategory> board = await GetBoardAsync(q.Id);

                if (IsEligible(board))
                {
                    result.Add(new FeudCandidate(q.Id, q.Prompt, board));
                }
            }

            return result;
        }

        /// <summary>
        /// The server-side activation rule: the question exists, is
        /// approved, is not already the active round, and its board has at
        /// least three answers. Having been a Feud round before is allowed.
        /// </summary>
        public async Task<bool> CanActivateAsync(int questionId)
        {
            bool basicRulesPass = await db.Questions.AnyAsync(q =>
                q.Id == questionId &&
                q.Status == QuestionStatus.Approved &&
                !q.IsFeudActive);

            return basicRulesPass && IsEligible(await GetBoardAsync(questionId));
        }

        /// <summary>Counts for the admin page. No player names or guesses.</summary>
        public async Task<FeudRoundStats> GetRoundStatsAsync(int questionId)
        {
            var attempts = await db.FeudAttempts
                .AsNoTracking()
                .Where(a => a.QuestionId == questionId)
                .Select(a => new { a.Score, Finished = a.CompletedAtUtc != null })
                .ToListAsync();

            var finished = attempts.Where(a => a.Finished).ToList();

            return new FeudRoundStats(
                attempts.Count,
                finished.Count,
                finished.Count == 0 ? null : finished.Average(a => a.Score));
        }

        // ---------------------------------------------------------------
        // Matching
        // ---------------------------------------------------------------

        /// <summary>
        /// Turns a guess or an answer into a simple comparable form:
        /// lowercase; apostrophes removed; any other character that is not a
        /// letter or digit becomes a space; spaces collapsed; a leading
        /// "a", "an", or "the" removed; and one trailing "s" removed (unless
        /// the word ends in "ss" or the text is 3 characters or shorter).
        /// Both sides of a comparison go through this same method.
        /// </summary>
        public static string Normalize(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            var builder = new StringBuilder(text.Length);

            foreach (char c in text.ToLowerInvariant())
            {
                if (c == '\'' || c == '’')
                {
                    continue; // "mom's" -> "moms"
                }

                builder.Append(char.IsLetterOrDigit(c) ? c : ' ');
            }

            string[] words = builder.ToString()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (words.Length > 1 && (words[0] == "a" || words[0] == "an" || words[0] == "the"))
            {
                words = words[1..];
            }

            string result = string.Join(' ', words);

            if (result.Length > 3 && result.EndsWith('s') && !result.EndsWith("ss"))
            {
                result = result[..^1];
            }

            return result;
        }

        /// <summary>
        /// Returns the ID of the board answer a normalized guess matches, or
        /// null. A guess matches if it equals an answer's category name or
        /// the text of any response assigned to that category. Names are
        /// checked first. Response texts are read here, on the server, and
        /// are never returned.
        /// </summary>
        public async Task<int?> MatchAsync(IReadOnlyList<RankedCategory> board, string normalizedGuess)
        {
            if (normalizedGuess.Length == 0)
            {
                return null;
            }

            foreach (RankedCategory answer in board)
            {
                if (Normalize(answer.Name) == normalizedGuess)
                {
                    return answer.CategoryId;
                }
            }

            List<int> ids = board.Select(b => b.CategoryId).ToList();

            var texts = await db.ResponseCategoryAssignments
                .AsNoTracking()
                .Where(a => ids.Contains(a.CanonicalCategoryId))
                .Select(a => new { a.CanonicalCategoryId, a.Response!.AnswerText })
                .ToListAsync();

            foreach (var row in texts)
            {
                if (Normalize(row.AnswerText) == normalizedGuess)
                {
                    return row.CanonicalCategoryId;
                }
            }

            return null;
        }

        // ---------------------------------------------------------------
        // Playing
        // ---------------------------------------------------------------

        /// <summary>
        /// Handles one guess from start to finish: checks it, creates the
        /// game on the first guess (with a board snapshot), records the
        /// guess as a reveal, repeat, or strike, ends the game when needed,
        /// and returns what happened. Never throws for expected problems.
        /// </summary>
        public async Task<FeudGuessResult> SubmitGuessAsync(string userId, int questionId, string? guessText)
        {
            string text = (guessText ?? string.Empty).Trim();
            string normalized = Normalize(text);

            if (text.Length == 0 || text.Length > MaxGuessLength || normalized.Length == 0)
            {
                return new FeudGuessResult(FeudGuessOutcome.Invalid,
                    $"Type a guess between 1 and {MaxGuessLength} characters.",
                    await GetPlayerStateAsync(userId));
            }

            Question? active = await GetActiveQuestionAsync();

            if (active is null || active.Id != questionId)
            {
                return new FeudGuessResult(FeudGuessOutcome.NotActive,
                    "That Feud round is not active.", null);
            }

            FeudAttempt? attempt = await db.FeudAttempts
                .Include(a => a.Guesses)
                .FirstOrDefaultAsync(a => a.PlayerId == userId && a.QuestionId == questionId);

            if (attempt is null)
            {
                // First guess: take the board snapshot now.
                List<RankedCategory> liveBoard = await GetBoardAsync(questionId);

                if (!IsEligible(liveBoard))
                {
                    return new FeudGuessResult(FeudGuessOutcome.NotActive,
                        "That Feud round is not available.", null);
                }

                attempt = new FeudAttempt
                {
                    PlayerId = userId,
                    QuestionId = questionId,
                    BoardCategoryIds = liveBoard.Select(c => c.CategoryId).ToArray(),
                    BoardPoints = liveBoard.Select(c => c.ResponseCount).ToArray(),
                    StartedAtUtc = DateTime.UtcNow,
                };

                db.FeudAttempts.Add(attempt);
            }
            else if (attempt.CompletedAtUtc is not null)
            {
                return new FeudGuessResult(FeudGuessOutcome.AlreadyFinished,
                    "You have already finished this round.",
                    await GetPlayerStateAsync(userId));
            }

            List<RankedCategory> board = await LoadSnapshotBoardAsync(attempt);
            int? matchedId = await MatchAsync(board, normalized);

            var revealedIds = attempt.Guesses
                .Where(g => g.MatchedCategoryId is not null)
                .Select(g => g.MatchedCategoryId!.Value)
                .ToHashSet();

            var guess = new FeudGuess
            {
                GuessText = text,
                GuessedAtUtc = DateTime.UtcNow,
            };

            FeudGuessOutcome outcome;
            string message;

            if (matchedId is null)
            {
                outcome = FeudGuessOutcome.Strike;
                guess.IsStrike = true;
                int strikes = attempt.Guesses.Count(g => g.IsStrike) + 1;
                message = $"Not on the board. Strike {strikes} of {MaxStrikes}.";
            }
            else if (revealedIds.Contains(matchedId.Value))
            {
                outcome = FeudGuessOutcome.Duplicate;
                message = $"{NameOf(board, matchedId.Value)} is already on the board.";
            }
            else
            {
                outcome = FeudGuessOutcome.Revealed;
                guess.MatchedCategoryId = matchedId;
                revealedIds.Add(matchedId.Value);
                RankedCategory found = board.First(b => b.CategoryId == matchedId.Value);
                message = $"{found.Name} is on the board for {found.ResponseCount} points.";
            }

            attempt.Guesses.Add(guess);

            // The game ends on three strikes, a full board, or the guess cap.
            int strikeCount = attempt.Guesses.Count(g => g.IsStrike);
            bool boardCleared = revealedIds.Count == attempt.BoardCategoryIds.Length;

            if (strikeCount >= MaxStrikes || boardCleared || attempt.Guesses.Count >= MaxGuessesPerGame)
            {
                attempt.CompletedAtUtc = DateTime.UtcNow;
                attempt.Score = ScoreFor(attempt, revealedIds);
                message += boardCleared
                    ? " You found every answer!"
                    : " Game over.";
            }

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // A unique index caught a second tab doing the same thing at
                // the same moment. Nothing was saved; start fresh.
                db.ChangeTracker.Clear();
                return new FeudGuessResult(FeudGuessOutcome.Invalid,
                    "Your game changed in another tab. Please try again.",
                    await GetPlayerStateAsync(userId));
            }

            return new FeudGuessResult(outcome, message, await GetPlayerStateAsync(userId));
        }

        /// <summary>
        /// What the current player may see about the active round, or null
        /// if no round is playable. Before the first guess it shows only how
        /// many slots the board has. Hidden answer names are never included.
        /// </summary>
        public async Task<FeudStateDto?> GetPlayerStateAsync(string userId)
        {
            Question? active = await GetActiveQuestionAsync();

            if (active is null)
            {
                return null;
            }

            FeudAttempt? attempt = await db.FeudAttempts
                .AsNoTracking()
                .Include(a => a.Guesses)
                .FirstOrDefaultAsync(a => a.PlayerId == userId && a.QuestionId == active.Id);

            if (attempt is null)
            {
                List<RankedCategory> liveBoard = await GetBoardAsync(active.Id);

                if (!IsEligible(liveBoard))
                {
                    return null;
                }

                return new FeudStateDto
                {
                    QuestionId = active.Id,
                    Prompt = active.Prompt,
                    SlotCount = liveBoard.Count,
                };
            }

            List<RankedCategory> board = await LoadSnapshotBoardAsync(attempt);
            bool complete = attempt.CompletedAtUtc is not null;

            var revealedIds = attempt.Guesses
                .Where(g => g.MatchedCategoryId is not null)
                .Select(g => g.MatchedCategoryId!.Value)
                .ToHashSet();

            var state = new FeudStateDto
            {
                QuestionId = active.Id,
                Prompt = active.Prompt,
                SlotCount = attempt.BoardCategoryIds.Length,
                Strikes = attempt.Guesses.Count(g => g.IsStrike),
                Score = ScoreFor(attempt, revealedIds),
                HasStarted = true,
                IsComplete = complete,
            };

            for (int i = 0; i < board.Count; i++)
            {
                RankedCategory answer = board[i];
                bool found = revealedIds.Contains(answer.CategoryId);

                // Only answers the player found, or every answer once the game is over.
                if (found || complete)
                {
                    state.Revealed.Add(new FeudRevealedAnswer(i + 1, answer.Name, answer.ResponseCount, found));
                }
            }

            foreach (FeudGuess g in attempt.Guesses.OrderBy(g => g.GuessedAtUtc).ThenBy(g => g.Id))
            {
                string result = g.IsStrike ? "✗ Strike"
                    : g.MatchedCategoryId is int id ? $"✓ {NameOf(board, id)}"
                    : "Already on the board";

                state.Guesses.Add(new FeudGuessLine(g.GuessText, result));
            }

            return state;
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        /// <summary>
        /// Rebuilds the board from an attempt's snapshot, in rank order, with
        /// the categories' current names. A category deleted since the game
        /// started is left out.
        /// </summary>
        private async Task<List<RankedCategory>> LoadSnapshotBoardAsync(FeudAttempt attempt)
        {
            List<int> ids = attempt.BoardCategoryIds.ToList();

            Dictionary<int, string> names = await db.CanonicalCategories
                .AsNoTracking()
                .Where(c => ids.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, c => c.Name);

            var board = new List<RankedCategory>();

            for (int i = 0; i < attempt.BoardCategoryIds.Length; i++)
            {
                int id = attempt.BoardCategoryIds[i];

                if (names.TryGetValue(id, out string? name))
                {
                    board.Add(new RankedCategory(id, name, attempt.BoardPoints[i]));
                }
            }

            return board;
        }

        /// <summary>Sum of the snapshot points of the answers the player revealed.</summary>
        private static int ScoreFor(FeudAttempt attempt, IReadOnlySet<int> revealedIds)
        {
            int score = 0;

            for (int i = 0; i < attempt.BoardCategoryIds.Length; i++)
            {
                if (revealedIds.Contains(attempt.BoardCategoryIds[i]))
                {
                    score += attempt.BoardPoints[i];
                }
            }

            return score;
        }

        private static string NameOf(IReadOnlyList<RankedCategory> board, int categoryId) =>
            board.FirstOrDefault(b => b.CategoryId == categoryId)?.Name ?? "That answer";
    }
}
