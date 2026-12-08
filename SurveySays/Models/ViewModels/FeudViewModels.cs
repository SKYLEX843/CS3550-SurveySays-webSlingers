// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;

namespace SurveySays.Models.ViewModels
{
    // NEW (A10): view models for Survey Feud.

    // ---------------------------------------------------------------
    // Player (step 6)
    // ---------------------------------------------------------------

    public enum FeudPageState
    {
        Unavailable, // no active round, or its board is too small
        Play,        // the player can still guess
        Finished     // the player's game is over
    }

    /// <summary>
    /// One slot on the board. Name and Points are filled in ONLY when the
    /// slot is revealed, so a hidden answer can never reach the HTML.
    /// </summary>
    public class FeudSlotViewModel
    {
        public int Rank { get; set; }

        public bool IsRevealed { get; set; }

        public string? Name { get; set; }

        public int? Points { get; set; }

        /// <summary>True if this player found it (false = shown only because the game is over).</summary>
        public bool FoundByYou { get; set; }
    }

    /// <summary>One line of the player's own guess history.</summary>
    public class FeudGuessHistoryViewModel
    {
        public string Text { get; set; } = string.Empty;

        public string Result { get; set; } = string.Empty;
    }

    /// <summary>Everything the player-facing Feud page shows.</summary>
    public class FeudIndexViewModel
    {
        public FeudPageState State { get; set; }

        public int QuestionId { get; set; }

        public string Prompt { get; set; } = string.Empty;

        public List<FeudSlotViewModel> Slots { get; set; } = new();

        public int Strikes { get; set; }

        public int MaxStrikes { get; set; }

        public int Score { get; set; }

        public List<FeudGuessHistoryViewModel> Guesses { get; set; } = new();
    }

    /// <summary>
    /// What the guess form posts. The server ignores a QuestionId that is
    /// not the active round, and FeudService validates the text again.
    /// </summary>
    public class FeudGuessInputModel
    {
        public int QuestionId { get; set; }

        [Required(ErrorMessage = "Type a guess before submitting.")]
        [StringLength(100, ErrorMessage = "A guess can be at most 100 characters.")]
        public string? Guess { get; set; }
    }

    // ---------------------------------------------------------------
    // Admin (step 5)
    // ---------------------------------------------------------------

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
