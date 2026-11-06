// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SurveySays.Models.DbModels
{
    /// <summary>
    /// A standardized category name (for example "Knife") that groups many
    /// differently worded responses to the same question. A category
    /// belongs to exactly one question, and its name is unique within that
    /// question.
    /// </summary>
    [Index(nameof(QuestionId), nameof(Name), IsUnique = true)]
    public class CanonicalCategory
    {
        public int Id { get; set; }

        public int QuestionId { get; set; }

        [ForeignKey(nameof(QuestionId))]
        public Question? Question { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }

        public ICollection<ResponseCategoryAssignment> Assignments { get; set; }
            = new List<ResponseCategoryAssignment>();
    }
}
