// Daniel Endara Guarderas
// Prameswara Wardhana

namespace SurveySays.Models.ViewModels
{
    // NEW (A10): view models for Survey Feud. The player view models are
    // added in step 6.

    /// <summary>One board answer as an admin sees it: name and response count.</summary>
    public class FeudAdminAnswerViewModel
    {
        public int Rank { get; set; }

        public string Name { get; set; } = string.Empty;

        public int ResponseCount { get; set; }
    }

    /// <summary>A question the admin can activate, with the board it would get.</summary>
    public class FeudEligibleQuestionViewModel
    {
        public int Id { get; set; }

        public string Prompt { get; set; } = string.Empty;

        public List<FeudAdminAnswerViewModel> Answers { get; set; } = new();
    }

    /// <summary>Everything the Feud admin page shows.</summary>
    public class FeudAdminIndexViewModel
    {
        public int? ActiveQuestionId { get; set; }

        public string? ActivePrompt { get; set; }

        /// <summary>The active question's current board. Players who already started keep their snapshot.</summary>
        public List<FeudAdminAnswerViewModel> ActiveBoard { get; set; } = new();

        public int GamesStarted { get; set; }

        public int GamesFinished { get; set; }

        /// <summary>Average final score of finished games, or null if none have finished.</summary>
        public double? AverageScore { get; set; }

        public List<FeudEligibleQuestionViewModel> EligibleQuestions { get; set; } = new();
    }
}
