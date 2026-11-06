// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;

namespace SurveySays.Models.ViewModels
{
    /// <summary>
    /// The data posted by the "answer a question" form. Only the question
    /// ID and the answer text come from the browser. The user is always the
    /// signed-in user, and the prompt is read from the database for display,
    /// never trusted from the form.
    /// </summary>
    public class ResponseCreateViewModel
    {
        public int QuestionId { get; set; }

        // Display only; filled in by the controller.
        public string? QuestionPrompt { get; set; }

        [Required(ErrorMessage = "Please enter an answer.")]
        [StringLength(500, ErrorMessage = "Your answer can be at most 500 characters.")]
        [Display(Name = "Your answer")]
        public string AnswerText { get; set; } = string.Empty;
    }
}
