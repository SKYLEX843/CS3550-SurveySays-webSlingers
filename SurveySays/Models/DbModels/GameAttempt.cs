// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;

namespace SurveySays.Models.DbModels
{
    /// <summary>
    /// One player's single, completed Ordering Game attempt for one question.
    /// The unique index on (PlayerId, QuestionId) means a player can play a
    /// question only once, even if the form is posted by hand. The player
    /// and question are stored as foreign keys, so names and prompts are
    /// never duplicated here.
    /// </summary>
    [Index(nameof(PlayerId), nameof(QuestionId), IsUnique = true)]
    public class GameAttempt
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
        /// The five canonical-category IDs in the exact order the player
        /// submitted them (first through fifth). Stored in one PostgreSQL
        /// integer[] cell.
        /// </summary>
        [Required]
        [Column(TypeName = "integer[]")]
        public int[] OrderedCategoryIds { get; set; } = Array.Empty<int>();

        /// <summary>
        /// The correct ranking at the moment the game was played, saved as a
        /// historical snapshot. Later responses or recategorization will not
        /// change how this attempt was scored.
        /// </summary>
        [Required]
        [Column(TypeName = "integer[]")]
        public int[] CorrectCategoryIds { get; set; } = Array.Empty<int>();

        /// <summary>Number of positions the player got right, 0 to 5.</summary>
        [Range(0, 5)]
        public int Score { get; set; }

        public DateTime CompletedAtUtc { get; set; }
    }
}
