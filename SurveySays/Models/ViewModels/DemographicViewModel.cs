// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;

namespace SurveySays.Models.ViewModels
{
    /// <summary>
    /// Represents the demographic information entered and displayed by the
    /// Survey Says application.
    /// </summary>
    public class DemographicViewModel : IValidatableObject
    {
        /// <summary>
        /// Gets or sets the respondent's birth year.
        /// This value is validated manually in the controller.
        /// </summary>
        public int? BirthYear { get; set; }

        /// <summary>
        /// Gets or sets the respondent's current country.
        /// </summary>
        [Required(ErrorMessage = "Please enter your country.")]
        [StringLength(
            100,
            MinimumLength = 2,
            ErrorMessage = "Country must be between 2 and 100 characters.")]
        [RegularExpression(
            @"^[A-Za-z\s'-]+$",
            ErrorMessage = "Country may contain letters, spaces, apostrophes, and hyphens only.")]
        public string? Country { get; set; }

        /// <summary>
        /// Gets or sets the highest level of education completed by the respondent.
        /// </summary>
        [Required(ErrorMessage = "Please select your education level.")]
        [EnumDataType(typeof(EducationLevel))]
        [Display(Name = "Highest level of education completed")]
        public EducationLevel? EducationLevel { get; set; }

        /// <summary>
        /// Gets or sets the respondent's hair color.
        /// </summary>
        [Display(Name = "Hair color")]
        [EnumDataType(typeof(HairColor))]
        public HairColor? HairColor { get; set; }

        /// <summary>
        /// Gets or sets the respondent's state, province, or broad region.
        /// </summary>
        [StringLength(
            100,
            ErrorMessage = "State, province, or region cannot exceed 100 characters.")]
        [RegularExpression(
            @"^[A-Za-z\s'-]+$",
            ErrorMessage = "State, province, or region may contain letters, spaces, apostrophes, and hyphens only.")]
        [Display(Name = "State, province, or region")]
        public string? Region { get; set; }

        /// <summary>
        /// Gets or sets the respondent's current community type.
        /// </summary>
        [EnumDataType(typeof(CommunityType))]
        [Display(Name = "Current community type")]
        public CommunityType? CommunityType { get; set; }

        /// <summary>
        /// Gets or sets the number of countries the respondent has lived in.
        /// </summary>
        [Range(
            1,
            250,
            ErrorMessage = "Number of countries lived in must be between 1 and 250.")]
        [Display(Name = "Number of countries lived in")]
        public int? CountriesLivedIn { get; set; }

        /// <summary>
        /// Gets or sets whether the respondent considers themselves a pet person.
        /// </summary>
        [Display(Name = "Considers themselves a pet person")]
        public bool? IsPetPerson { get; set; }

        /// <summary>
        /// Gets or sets the number of siblings the respondent has.
        /// </summary>
        [Range(
            0,
            50,
            ErrorMessage = "Number of siblings must be between 0 and 50.")]
        [Display(Name = "Number of siblings")]
        public int? NumberOfSiblings { get; set; }

        /// <summary>
        /// Gets or sets the respondent's birth order.
        /// </summary>
        [EnumDataType(typeof(BirthOrder))]
        [Display(Name = "Birth order")]
        public BirthOrder? BirthOrder { get; set; }

        /// <summary>
        /// Gets or sets the respondent's primary method of transportation.
        /// </summary>
        [EnumDataType(typeof(TransportationMethod))]
        [Display(Name = "Primary method of transportation")]
        public TransportationMethod? PrimaryTransportation { get; set; }

        /// <summary>
        /// Gets or sets whether the respondent is currently a student.
        /// </summary>
        [Display(Name = "Currently a student")]
        public bool? IsCurrentlyStudent { get; set; }

        /// <summary>
        /// Gets or sets the respondent's field of study or primary educational area.
        /// </summary>
        [Display(Name = "Field of study or primary educational area")]
        public string? FieldOfStudy { get; set; }

        /// <summary>
        /// Gets or sets whether the respondent has ever had a part-time job.
        /// </summary>
        [Display(Name = "Has ever had a part-time job")]
        public bool? HasHadPartTimeJob { get; set; }

        /// <summary>
        /// Gets or sets whether the respondent has ever had a full-time job.
        /// </summary>
        [Display(Name = "Has ever had a full-time job")]
        public bool? HasHadFullTimeJob { get; set; }

        /// <summary>
        /// Gets or sets the number of years the respondent has worked full-time.
        /// </summary>
        [Display(Name = "Number of years worked full-time")]
        public int? YearsWorkedFullTime { get; set; }

        /// <summary>
        /// Gets or sets whether the respondent is retired.
        /// </summary>
        public bool? Retired { get; set; }

        /// <summary>
        /// Gets or sets the respondent's primary computer operating system.
        /// </summary>
        [EnumDataType(typeof(OperatingSystemType))]
        [Display(Name = "Primary computer operating system")]
        public OperatingSystemType? ComputerOperatingSystem { get; set; }

        /// <summary>
        /// Gets or sets the respondent's primary phone type.
        /// </summary>
        [EnumDataType(typeof(PhoneType))]
        [Display(Name = "Primary phone type")]
        public PhoneType? PhoneType { get; set; }

        /// <summary>
        /// Gets or sets whether the respondent considers themselves a gamer.
        /// </summary>
        public bool? Gamer { get; set; }

        /// <summary>
        /// Gets or sets the respondent's handedness.
        /// </summary>
        [EnumDataType(typeof(Handedness))]
        public Handedness? Handedness { get; set; }

        /// <summary>
        /// Gets or sets whether the respondent identifies more as a morning
        /// person or a night person.
        /// </summary>
        [EnumDataType(typeof(MorningNightPreference))]
        [Display(Name = "Morning person or night person")]
        public MorningNightPreference? MorningNightPreference { get; set; }

        /// <summary>
        /// Gets or sets the respondent's general risk tolerance.
        /// </summary>
        [EnumDataType(typeof(RiskTolerance))]
        [Display(Name = "Risk tolerance")]
        public RiskTolerance? RiskTolerance { get; set; }

        /// <summary>
        /// Gets or sets the respondent's general planning style.
        /// </summary>
        [EnumDataType(typeof(PlanningStyle))]
        [Display(Name = "Planning style")]
        public PlanningStyle? PlanningStyle { get; set; }

        /// <summary>
        /// Gets or sets the respondent's family financial situation while growing up.
        /// </summary>
        [EnumDataType(typeof(FinancialSituation))]
        [Display(Name = "Family financial situation while growing up")]
        public FinancialSituation? FamilyFinancialSituation { get; set; }

        /// <summary>
        /// Gets or sets the respondent's relationship or marital status.
        /// </summary>
        [EnumDataType(typeof(RelationshipStatus))]
        [Display(Name = "Relationship or marital status")]
        public RelationshipStatus? RelationshipStatus { get; set; }

        /// <summary>
        /// Gets or sets the respondent's gender.
        /// </summary>
        [EnumDataType(typeof(Gender))]
        public Gender? Gender { get; set; }

        /// <summary>
        /// Gets or sets the respondent's general political leaning.
        /// </summary>
        [EnumDataType(typeof(PoliticalLeaning))]
        [Display(Name = "General political leaning")]
        public PoliticalLeaning? PoliticalLeaning { get; set; }

        /// <summary>
        /// Validates the relationship between full-time job history and the
        /// number of years worked full-time.
        /// </summary>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (HasHadFullTimeJob == true)
            {
                if (YearsWorkedFullTime == null)
                {
                    yield return new ValidationResult(
                        "Please enter the number of years you have worked full-time.",
                        new[] { nameof(YearsWorkedFullTime) });
                }
                else if (YearsWorkedFullTime < 0 || YearsWorkedFullTime > 80)
                {
                    yield return new ValidationResult(
                        "Years worked full-time must be between 0 and 80.",
                        new[] { nameof(YearsWorkedFullTime) });
                }
            }
            else if (YearsWorkedFullTime != null)
            {
                yield return new ValidationResult(
                    "Years worked full-time must be blank if you have not had a full-time job.",
                    new[] { nameof(YearsWorkedFullTime) });
            }
        }
    }
}