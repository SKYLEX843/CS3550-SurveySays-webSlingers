// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SurveySays.Data;

namespace SurveySays.Models.DbModels
{
    public enum QuestionType
    {
        Freeform,
        MultipleChoice,
        TrueFalse,
        SelectAllThatApply
    }

    public enum QuestionStatus
    {
        Draft,
        PendingApproval,
        Approved,
        Rejected
    }

    public enum RejectionReason
    {
        Inappropriate,
        TooComplex,
        AlreadyInSystem,
        Unclear,
        Biased,
        Other
    }

    public class Question
    {
        public int Id { get; set; }

        [Required]
        public string Prompt { get; set; } = string.Empty;

        public QuestionType QuestionType { get; set; } = QuestionType.Freeform;

        public QuestionStatus Status { get; set; } = QuestionStatus.Draft;

        [Required]
        public string AuthorId { get; set; } = string.Empty;

        [ForeignKey(nameof(AuthorId))]
        public ApplicationUser? Author { get; set; }

        public string? ReviewerId { get; set; }

        [ForeignKey(nameof(ReviewerId))]
        public ApplicationUser? Reviewer { get; set; }

        public RejectionReason? RejectionReason { get; set; }

        public string? RejectionNote { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime UpdatedAtUtc { get; set; }

        public DateTime? ReviewedAtUtc { get; set; }
    }
}