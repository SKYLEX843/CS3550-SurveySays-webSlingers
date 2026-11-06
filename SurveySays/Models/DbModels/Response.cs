// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;

namespace SurveySays.Models.DbModels
{
    /// <summary>
    /// One user's original free-form answer to one approved question. The
    /// text is stored exactly as submitted and is never changed by the AI
    /// categorization workflow. The unique index on (UserId, QuestionId)
    /// means a user can answer a given question at most once, even if they
    /// send the form request by hand.
    /// </summary>
    [Index(nameof(UserId), nameof(QuestionId), IsUnique = true)]
    public class Response
    {
        public int Id { get; set; }

        public int QuestionId { get; set; }

        [ForeignKey(nameof(QuestionId))]
        public Question? Question { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        [Required]
        [StringLength(500)]
        public string AnswerText { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }

        /// <summary>
        /// The approved category assignment for this response, or null if
        /// the response has not been categorized yet. A response has at
        /// most one assignment.
        /// </summary>
        public ResponseCategoryAssignment? Assignment { get; set; }
    }
}
