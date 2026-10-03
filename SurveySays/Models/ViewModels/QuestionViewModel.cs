// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;

namespace SurveySays.Models.ViewModels
{
    /// <summary>
    /// Represents the data a user submits when creating or editing one of
    /// their own survey questions. Workflow fields such as status, author,
    /// and reviewer are never exposed here — they are controlled entirely
    /// by the controller and the admin review process.
    /// </summary>
    public class QuestionViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the question being edited. Null when
        /// creating a brand-new question.
        /// </summary>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the text of the proposed survey question.
        /// </summary>
        [Required(ErrorMessage = "Please enter your question.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Question must be between 5 and 500 characters.")]
        [Display(Name = "Question")]
        public string Prompt { get; set; } = string.Empty;
    }
}