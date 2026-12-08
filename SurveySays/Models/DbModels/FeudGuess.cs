// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SurveySays.Models.DbModels
{
    /// <summary>
    /// NEW (A10): one guess typed by a player during a Survey Feud game.
    /// A guess either revealed a board answer (MatchedCategoryId is set),
    /// was a strike (IsStrike is true), or repeated an answer that was
    /// already revealed (neither; it costs nothing).
    ///
    /// The unique index on (FeudAttemptId, MatchedCategoryId), configured
    /// in ApplicationDbContext, stops the same answer from being revealed
    /// twice in one game.
    /// </summary>
    public class FeudGuess
    {
        public int Id { get; set; }

        public int FeudAttemptId { get; set; }

        [ForeignKey(nameof(FeudAttemptId))]
        public FeudAttempt? FeudAttempt { get; set; }

        /// <summary>The player's own text, trimmed. Shown only to that player.</summary>
        [Required]
        [StringLength(100)]
        public string GuessText { get; set; } = string.Empty;

        /// <summary>
        /// The board category this guess revealed, or null if it revealed
        /// nothing (a strike or a repeat).
        /// </summary>
        public int? MatchedCategoryId { get; set; }

        [ForeignKey(nameof(MatchedCategoryId))]
        public CanonicalCategory? MatchedCategory { get; set; }

        public bool IsStrike { get; set; }

        public DateTime GuessedAtUtc { get; set; }
    }
}
