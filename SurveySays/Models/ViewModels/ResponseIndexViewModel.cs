// Daniel Endara Guarderas
// Prameswara Wardhana

namespace SurveySays.Models.ViewModels
{
    /// <summary>
    /// One approved question the signed-in user has not answered yet.
    /// </summary>
    public class UnansweredQuestionViewModel
    {
        public int QuestionId { get; set; }

        public string Prompt { get; set; } = string.Empty;
    }

    /// <summary>
    /// One question the signed-in user already answered, with their answer.
    /// </summary>
    public class AnsweredQuestionViewModel
    {
        public string Prompt { get; set; } = string.Empty;

        public string AnswerText { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }
    }

    /// <summary>
    /// Everything the Responses Index page displays.
    /// </summary>
    public class ResponseIndexViewModel
    {
        public List<UnansweredQuestionViewModel> Unanswered { get; set; } = new();

        public List<AnsweredQuestionViewModel> Answered { get; set; } = new();
    }
}
