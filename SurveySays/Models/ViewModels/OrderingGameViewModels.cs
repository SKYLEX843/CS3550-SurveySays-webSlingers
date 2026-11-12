// Daniel Endara Guarderas
// Prameswara Wardhana

using SurveySays.Services;

namespace SurveySays.Models.ViewModels
{
    public enum OrderingGameState
    {
        Unavailable,
        Play,
        Played
    }

    /// <summary>A category on the game board. It carries no counts, so the answer is not leaked.</summary>
    public class OrderingGameCategoryViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }

    public class OrderingGameResultRowViewModel
    {
        public int Position { get; set; }

        public string YourChoice { get; set; } = string.Empty;

        public string CorrectChoice { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }
    }

    /// <summary>Everything the player-facing Index page shows, in one of three states.</summary>
    public class OrderingGameIndexViewModel
    {
        public OrderingGameState State { get; set; }

        public int QuestionId { get; set; }

        public string Prompt { get; set; } = string.Empty;

        /// <summary>Shuffled categories, only when State is Play.</summary>
        public List<OrderingGameCategoryViewModel> Categories { get; set; } = new();

        /// <summary>The player's completed result, only when State is Played.</summary>
        public List<OrderingGameResultRowViewModel> Results { get; set; } = new();

        public int Score { get; set; }

        public DateTime? CompletedAtUtc { get; set; }
    }

    /// <summary>What the browser posts when a player submits an order.</summary>
    public class OrderingGameSubmitModel
    {
        public int QuestionId { get; set; }

        public int[]? OrderedCategoryIds { get; set; }
    }

    public class LeaderboardRowViewModel
    {
        public int Rank { get; set; }

        public string Player { get; set; } = string.Empty;

        public int TotalScore { get; set; }

        public int GamesPlayed { get; set; }

        public int PerfectGames { get; set; }

        public bool IsCurrentUser { get; set; }
    }

    public class EligibleQuestionViewModel
    {
        public int Id { get; set; }

        public string Prompt { get; set; } = string.Empty;
    }

    public class AdminGamePlayerViewModel
    {
        public string Player { get; set; } = string.Empty;

        public int Score { get; set; }

        public DateTime CompletedAtUtc { get; set; }
    }

    public class OrderingGameAdminIndexViewModel
    {
        public int? ActiveQuestionId { get; set; }

        public string? ActivePrompt { get; set; }

        public int PlayerCount { get; set; }

        public double AverageScore { get; set; }

        /// <summary>How many players got 0, 1, 2, 3, 4, and 5 positions right.</summary>
        public int[] ScoreDistribution { get; set; } = new int[OrderingGameService.CategoriesPerGame + 1];

        public List<AdminGamePlayerViewModel> Players { get; set; } = new();

        public List<EligibleQuestionViewModel> EligibleQuestions { get; set; } = new();
    }

    public class RankedCategoryViewModel
    {
        public int Rank { get; set; }

        public string Name { get; set; } = string.Empty;

        public int ResponseCount { get; set; }
    }

    public class OrderingGameReviewViewModel
    {
        public int QuestionId { get; set; }

        public string Prompt { get; set; } = string.Empty;

        public string AuthorEmail { get; set; } = string.Empty;

        public int TotalResponses { get; set; }

        public int CategorizedResponses { get; set; }

        public List<RankedCategoryViewModel> TopCategories { get; set; } = new();

        /// <summary>The prompt of the question that is active now, which activating this one would replace.</summary>
        public string? CurrentlyActivePrompt { get; set; }
    }

    /// <summary>One row of the Admin Dashboard user table.</summary>
    public class AdminUserRowViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Roles { get; set; } = string.Empty;

        public int ResponseCount { get; set; }

        public int GamesPlayed { get; set; }

        public int TotalScore { get; set; }
    }
}
