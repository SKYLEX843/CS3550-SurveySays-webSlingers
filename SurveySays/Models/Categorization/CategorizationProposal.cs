// Daniel Endara Guarderas
// Prameswara Wardhana

namespace SurveySays.Models.Categorization
{
    /// <summary>
    /// A validated, NOT-yet-saved set of category assignments proposed by the
    /// AI. It lives only in the server's memory cache until an administrator
    /// approves it, so nothing reaches the database before approval.
    /// </summary>
    public class CategorizationProposal
    {
        public string ProposalId { get; set; } = string.Empty;

        public int QuestionId { get; set; }

        /// <summary>The administrator who requested it; only they can approve it.</summary>
        public string AdminId { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }

        public List<ProposedCategory> Categories { get; set; } = new();

        /// <summary>Things the validator corrected or ignored in the AI's answer.</summary>
        public List<string> Warnings { get; set; } = new();
    }

    public class ProposedCategory
    {
        public string Name { get; set; } = string.Empty;

        /// <summary>The ID of the existing category, or null for a brand-new one.</summary>
        public int? ExistingCategoryId { get; set; }

        public bool IsExisting => ExistingCategoryId.HasValue;

        public List<ProposedResponse> Responses { get; set; } = new();
    }

    public class ProposedResponse
    {
        public int ResponseId { get; set; }

        public string AnswerText { get; set; } = string.Empty;
    }
}
