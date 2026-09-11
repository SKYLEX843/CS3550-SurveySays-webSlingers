using System.ComponentModel.DataAnnotations;

namespace SurveySays.Models
{
    /// <summary>
    /// Represents a single user's demographic survey answers. Some fields are
    /// required, some are optional (nullable), and cross-field validation for
    /// this model is handled in the controller rather than here, since data
    /// annotations can only validate one property at a time.
    /// </summary>
    public class Demographics
    {
        /// <summary>The four-digit year the respondent was born.</summary>
        [Required(ErrorMessage = "Please enter your birth year.")]
        [Range(1900, 2026, ErrorMessage = "Birth year must be between 1900 and 2026.")]
        [Display(Name = "Birth year")]
        public int? BirthYear { get; set; }

        /// <summary>The country the respondent currently resides in.</summary>
        [Required(ErrorMessage = "Please enter your country.")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Country must contain letters only.")]
        [Display(Name = "Country")]
        public string? Country { get; set; }

        /// <summary>State, province, or region within the respondent's country. Optional.</summary>
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "State or region must contain letters only.")]
        [Display(Name = "State or region")]
        public string? StateOrRegion { get; set; }

        /// <summary>Total number of distinct countries the respondent has lived in.</summary>
        [Required(ErrorMessage = "Please enter the number of countries you have lived in.")]
        [Range(1, 250, ErrorMessage = "Enter a number between 1 and 250.")]
        [Display(Name = "Number of countries lived in")]
        public int? CountriesLivedIn { get; set; }

        /// <summary>The type of community the respondent grew up or currently lives in. Optional.</summary>
        [Display(Name = "Community type")]
        public string? CommunityType { get; set; }

        /// <summary>Highest level of education completed.</summary>
        [Required(ErrorMessage = "Please select your education level.")]
        [Display(Name = "Education level")]
        public string? EducationLevel { get; set; }

        /// <summary>Whether the respondent self-identifies as a morning or night person. Optional.</summary>
        [Display(Name = "Morning or night preference")]
        public string? MorningNightPreference { get; set; }

        /// <summary>Self-described political leaning. Optional and sensitive; "Prefer not to answer" is a valid choice.</summary>
        [Display(Name = "Political leaning")]
        public string? PoliticalLeaning { get; set; }

        /// <summary>Whether the respondent has ever held a full-time job.</summary>
        [Required(ErrorMessage = "Please indicate whether you have ever had a full-time job.")]
        [Display(Name = "Have you ever had a full-time job?")]
        public bool? HasHadFullTimeJob { get; set; }

        /// <summary>
        /// Total years worked full-time. Must be 0 if <see cref="HasHadFullTimeJob"/> is false;
        /// this relationship is enforced in the controller, not here.
        /// </summary>
        [Range(0, 90, ErrorMessage = "Enter a number between 0 and 90.")]
        [Display(Name = "Years worked full-time")]
        public int? YearsWorkedFullTime { get; set; }
    }
}