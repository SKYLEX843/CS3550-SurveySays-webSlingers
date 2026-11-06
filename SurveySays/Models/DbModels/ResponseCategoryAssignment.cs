// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SurveySays.Models.DbModels
{
    /// <summary>
    /// Records which canonical category an administrator approved for one
    /// response. The unique index on ResponseId means a response has at
    /// most one approved category, while a category can be linked to many
    /// responses.
    ///
    /// The database cannot easily guarantee that the response and the
    /// category belong to the SAME question, so the application checks
    /// that rule in code before saving (see the categorization approval
    /// workflow).
    /// </summary>
    [Index(nameof(ResponseId), IsUnique = true)]
    public class ResponseCategoryAssignment
    {
        public int Id { get; set; }

        public int ResponseId { get; set; }

        [ForeignKey(nameof(ResponseId))]
        public Response? Response { get; set; }

        public int CanonicalCategoryId { get; set; }

        [ForeignKey(nameof(CanonicalCategoryId))]
        public CanonicalCategory? CanonicalCategory { get; set; }

        public DateTime AssignedAtUtc { get; set; }
    }
}
