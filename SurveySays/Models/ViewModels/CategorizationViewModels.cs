// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;

namespace SurveySays.Models.ViewModels
{
    /// <summary>One row of the categorization dashboard.</summary>
    public class CategorizationQuestionSummaryViewModel
    {
        public int QuestionId { get; set; }

        public string Prompt { get; set; } = string.Empty;

        public int ResponseCount { get; set; }

        public int CategoryCount { get; set; }

        public int CategorizedCount { get; set; }

        public int UncategorizedCount => ResponseCount - CategorizedCount;
    }

    public class UncategorizedResponseViewModel
    {
        public int Id { get; set; }

        public string AnswerText { get; set; } = string.Empty;
    }

    /// <summary>Data displayed on the Categorize page.</summary>
    public class CategorizeViewModel
    {
        public int QuestionId { get; set; }

        public string Prompt { get; set; } = string.Empty;

        public List<string> ExistingCategories { get; set; } = new();

        public List<UncategorizedResponseViewModel> UncategorizedResponses { get; set; } = new();

        /// <summary>How many responses one request can carry (batching).</summary>
        public int MaxPerRequest { get; set; }

        [StringLength(500)]
        [Display(Name = "Extra instructions for the AI (optional)")]
        public string? AdminInstructions { get; set; }
    }

    /// <summary>
    /// The only thing the Categorize form posts. The server reloads the
    /// question, categories, and responses itself rather than trusting the
    /// browser to send them.
    /// </summary>
    public class CategorizeInputModel
    {
        [StringLength(500)]
        public string? AdminInstructions { get; set; }
    }

    public class ProposedResponseViewModel
    {
        public int ResponseId { get; set; }

        public string AnswerText { get; set; } = string.Empty;
    }

    public class ProposedCategoryViewModel
    {
        public string Name { get; set; } = string.Empty;

        public bool IsExisting { get; set; }

        public List<ProposedResponseViewModel> Responses { get; set; } = new();
    }

    /// <summary>Data displayed on the Approve page.</summary>
    public class ApproveViewModel
    {
        public string ProposalId { get; set; } = string.Empty;

        public int QuestionId { get; set; }

        public string Prompt { get; set; } = string.Empty;

        public List<ProposedCategoryViewModel> Categories { get; set; } = new();

        public List<string> Warnings { get; set; } = new();

        public int TotalResponses => Categories.Sum(c => c.Responses.Count);

        public int NewCategoryCount => Categories.Count(c => !c.IsExisting);
    }
}
