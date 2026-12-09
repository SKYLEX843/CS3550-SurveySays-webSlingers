// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.EntityFrameworkCore;
using SurveySays.Data;

namespace SurveySays.Services
{
    /// <summary>One category in a ranking: its ID, name, and how many responses it holds.</summary>
    public record RankedCategory(int CategoryId, string Name, int ResponseCount);

    /// <summary>
    /// Ordering Game rules that do not belong in a controller: finding the
    /// five most popular categories, validating a submitted order, scoring
    /// it, and shuffling the board. The scoring and validation methods are
    /// static and pure, so they are easy to test and to change.
    /// </summary>
    public class OrderingGameService
    {
        /// <summary>The number of categories ranked in one game.</summary>
        public const int CategoriesPerGame = 5;

        private readonly ApplicationDbContext db;

        public OrderingGameService(ApplicationDbContext db)
        {
            this.db = db;
        }

        /// <summary>
        /// The most popular categories for a question, most popular first,
        /// counting only approved assignments. Ties are broken by name and
        /// then by ID so the ranking is always the same. Fewer than five
        /// results means the question is not eligible for the game.
        ///
        /// NEW (A10): <paramref name="take"/> says how many categories to
        /// return. It defaults to five, so the Ordering Game is unchanged;
        /// Survey Feud asks for up to eight.
        /// </summary>
        public async Task<List<RankedCategory>> GetTopCategoriesAsync(
            int questionId,
            int take = CategoriesPerGame,
            CancellationToken cancellationToken = default)
        {
            var rows = await db.ResponseCategoryAssignments
                .AsNoTracking()
                .Where(a => a.CanonicalCategory!.QuestionId == questionId)
                .GroupBy(a => new { a.CanonicalCategoryId, a.CanonicalCategory!.Name })
                .Select(g => new
                {
                    g.Key.CanonicalCategoryId,
                    g.Key.Name,
                    Count = g.Count()
                })
                .ToListAsync(cancellationToken);

            return rows
                .OrderByDescending(r => r.Count)
                .ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(r => r.CanonicalCategoryId)
                .Take(take)
                .Select(r => new RankedCategory(r.CanonicalCategoryId, r.Name, r.Count))
                .ToList();
        }

        /// <summary>
        /// A submission is valid only if it contains exactly the correct
        /// set of category IDs: the right count, no duplicates, and no ID
        /// that is not in the correct ranking.
        /// </summary>
        public static bool IsValidSubmission(
            IReadOnlyList<int>? ordered,
            IReadOnlyList<int> correct)
        {
            return ordered is not null
                && ordered.Count == correct.Count
                && ordered.Distinct().Count() == ordered.Count
                && !ordered.Except(correct).Any();
        }

        /// <summary>
        /// The number of positions where the player's category matches the
        /// correct one, from 0 to 5.
        /// </summary>
        public static int Score(IReadOnlyList<int> ordered, IReadOnlyList<int> correct)
        {
            int score = 0;

            for (int i = 0; i < correct.Count && i < ordered.Count; i++)
            {
                if (ordered[i] == correct[i])
                {
                    score++;
                }
            }

            return score;
        }

        /// <summary>
        /// Returns the categories in a random order that is not already the
        /// correct order, so the board never starts solved. The caller must
        /// not send the counts to the browser.
        /// </summary>
        public static List<RankedCategory> ShuffleForBoard(IReadOnlyList<RankedCategory> ranked)
        {
            RankedCategory[] board = ranked.ToArray();

            for (int attempt = 0; attempt < 10; attempt++)
            {
                Random.Shared.Shuffle(board);

                bool alreadySolved = board
                    .Select(c => c.CategoryId)
                    .SequenceEqual(ranked.Select(c => c.CategoryId));

                if (!alreadySolved)
                {
                    break;
                }
            }

            return board.ToList();
        }
    }
}
