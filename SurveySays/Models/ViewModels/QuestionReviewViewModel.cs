// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;
using SurveySays.Models.DbModels;

namespace SurveySays.Models.ViewModels
{
    /// <summary>
    /// Represents the data an administrator submits when reviewing a
    /// user's proposed question: the question's own text, its approval
    /// status, and (when rejecting) a reason and note explaining why.
    /// </summary>
    public class QuestionReviewViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 5)]
        [Display(Name = "Question")]
        public string Prompt { get; set; } = string.Empty;

        [Display(Name = "Status")]
        public QuestionStatus Status { get; set; }

        [Display(Name = "Rejection reason")]
        public RejectionReason? RejectionReason { get; set; }

        [Display(Name = "Rejection note")]
        [StringLength(500)]
        public string? RejectionNote { get; set; }
    }
}