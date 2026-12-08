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

        /// <summary>
        /// True while this question is the current Ordering Game round.
        /// Only one question is active at a time.
        /// </summary>
        public bool IsOrderingGameActive { get; set; }

        /// <summary>
        /// When this question was first made the Ordering Game round. A
        /// question with a value here has already been used and cannot be
        /// chosen again.
        /// </summary>
        public DateTime? OrderingGameActivatedAtUtc { get; set; }

        /// <summary>
        /// NEW (A10): true while this question is the current Survey Feud
        /// round. A filtered unique index (see ApplicationDbContext) allows
        /// only one active Feud question at a time. This is separate from
        /// IsOrderingGameActive so each game is controlled on its own.
        /// </summary>
        public bool IsFeudActive { get; set; }

        /// <summary>
        /// NEW (A10): when this question was most recently made the Feud
        /// round, or null if it has never been one. A question can be
        /// activated again after being turned off; players keep their saved
        /// attempts and still get one attempt per question.
        /// </summary>
        public DateTime? FeudActivatedAtUtc { get; set; }
    }
}