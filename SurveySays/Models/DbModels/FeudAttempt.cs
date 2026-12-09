// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;

namespace SurveySays.Models.DbModels
{
    /// <summary>
    /// NEW (A10): one player's single Survey Feud game for one question.
    /// The row is created on the player's first guess and finished when
    /// every answer is found or the player has three strikes. The unique
    /// index on (PlayerId, QuestionId) means a player can play a question
    /// only once, even if requests are sent by hand.
    ///
    /// Strikes and the running score are NOT stored here; they are counted
    /// from the Guesses rows, so two requests at the same moment cannot
    /// overwrite each other's counter.
    /// </summary>
    [Index(nameof(PlayerId), nameof(QuestionId), IsUnique = true)]
    public class FeudAttempt
    {
        public int Id { get; set; }

        [Required]
        public string PlayerId { get; set; } = string.Empty;

        [ForeignKey(nameof(PlayerId))]
        public ApplicationUser? Player { get; set; }

        public int QuestionId { get; set; }

        [ForeignKey(nameof(QuestionId))]
        public Question? Question { get; set; }

        /// <summary>
        /// The board's category IDs, best answer first, as they were when
        /// the game started. Like A8's CorrectCategoryIds, this snapshot
        /// keeps a game in progress from changing if responses are
        /// recategorized later.
        /// </summary>
        [Required]
        [Column(TypeName = "integer[]")]
        public int[] BoardCategoryIds { get; set; } = Array.Empty<int>();

        /// <summary>
        /// The points for each board answer, in the same order as
        /// BoardCategoryIds (BoardPoints[i] belongs to BoardCategoryIds[i]).
        /// Every value is at least MinimumGroupSize.
        /// </summary>
        [Required]
        [Column(TypeName = "integer[]")]
        public int[] BoardPoints { get; set; } = Array.Empty<int>();

        /// <summary>Final score, written once when the game ends; 0 while in progress.</summary>
        [Range(0, int.MaxValue)]
        public int Score { get; set; }

        public DateTime StartedAtUtc { get; set; }

        /// <summary>Null while the game is still being played.</summary>
        public DateTime? CompletedAtUtc { get; set; }

        public ICollection<FeudGuess> Guesses { get; set; } = new List<FeudGuess>();
    }
}
