using System.ComponentModel.DataAnnotations;

namespace SurveySays.Models.ViewModels
{
    /// <summary>Current type of community the user lives in.</summary>
    public enum CommunityType { Urban, Suburban, Rural }

    /// <summary>Highest level of education completed so far.</summary>
    public enum EducationLevel { HighSchool, SomeCollege, Bachelors, Graduate }

    /// <summary>Primary method of getting around day to day.</summary>
    public enum TransportationMethod { Car, PublicTransit, Bicycle, Walking, Other }

    /// <summary>Primary computer operating system used.</summary>
    public enum OperatingSystemType { Windows, MacOS, Linux, ChromeOS, Other }

    /// <summary>Primary phone type used.</summary>
    public enum PhoneType { iPhone, Android, Other }

    /// <summary>Dominant hand.</summary>
    public enum Handedness { LeftHanded, RightHanded, Ambidextrous }

    /// <summary>Preference for mornings versus nights.</summary>
    public enum MorningNightPreference { MorningPerson, NightPerson, NoPreference }

    /// <summary>General attitude toward risk.</summary>
    public enum RiskTolerance { RiskAverse, Moderate, RiskSeeking }

    /// <summary>Preferred style of planning ahead versus improvising.</summary>
    public enum PlanningStyle { Planner, Spontaneous, Mixed }

    /// <summary>Self-described family financial situation while growing up. Very optional.</summary>
    public enum FinancialSituation { StruggledFinancially, GotBy, Comfortable, Wealthy, PreferNotToAnswer }

    /// <summary>Current relationship or marital status. Very optional.</summary>
    public enum RelationshipStatus { Single, InARelationship, Married, Divorced, Widowed, PreferNotToAnswer }

    /// <summary>Self-described gender. Very optional.</summary>
    public enum Gender { Woman, Man, NonBinary, PreferToSelfDescribe, PreferNotToAnswer }

    /// <summary>General self-described political leaning. Very optional.</summary>
    public enum PoliticalLeaning { Left, CenterLeft, Center, CenterRight, Right, PreferNotToAnswer }

    /// <summary>
    /// Represents the demographic information collected from a single user.
    /// Design: refer demographics that make users curious; be cautios
    /// with demographics that make users feel safe. Required
    /// fields are limited to what Survey Says needs to form comparison
    /// groups; everything else is optional, and sensitive fields must never
    /// be required and must allow "Prefer not to answer."
    /// BirthYear and the HasHadFullTimeJob/YearsWorkedFullTime relationship
    /// are intentionally NOT decorated with [Required]/[Range] here, they
    /// are validated manually in the controller so we practice writing that
    /// logic ourselves.
    /// </summary>
    public class DemographicViewModel
    {
        // ----- Required fields -----

        /// <summary>The four-digit year the user was born. Required, but nullable so the
        /// controller can distinguish "left blank" from an actual submitted value; validated
        /// manually in the controller (1900 through the current year), not with attributes.</summary>
        [Display(Name = "Birth year")]
        public int? BirthYear { get; set; }

        /// <summary>The country the user currently lives in. Required.</summary>
        [Required(ErrorMessage = "Please enter your country.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Country must be between 2 and 100 characters.")]
        public string Country { get; set; } = string.Empty;

        /// <summary>Highest level of education completed so far. Required.</summary>
        [Required(ErrorMessage = "Please select your education level.")]
        [Display(Name = "Highest level of education completed")]
        [EnumDataType(typeof(EducationLevel))]
        public EducationLevel? EducationLevel { get; set; }

        // ----- Encouraged fields: Current Location and Living -----

        /// <summary>State, province, or broad region within the user's country. Encouraged, optional.</summary>
        [StringLength(100, ErrorMessage = "Region cannot exceed 100 characters.")]
        [Display(Name = "State, province, or region")]
        public string? Region { get; set; }

        /// <summary>Current type of community the user lives in. Encouraged, optional.</summary>
        [EnumDataType(typeof(CommunityType))]
        [Display(Name = "Community type")]
        public CommunityType? CommunityType { get; set; }

        /// <summary>Total number of distinct countries the user has lived in. Encouraged, optional.</summary>
        [Range(1, 250, ErrorMessage = "Countries lived in must be between 1 and 250.")]
        [Display(Name = "Number of countries lived in")]
        public int? CountriesLivedIn { get; set; }

        /// <summary>Whether the user considers themselves a pet person. Encouraged, optional.</summary>
        [Display(Name = "Considers themselves a pet person")]
        public bool? IsPetPerson { get; set; }

        /// <summary>Number of siblings the user has. Encouraged, optional.</summary>
        [Range(0, 30, ErrorMessage = "Number of siblings must be a non-negative number, 30 or less.")]
        [Display(Name = "Number of siblings")]
        public int? NumberOfSiblings { get; set; }

        /// <summary>The user's birth order among their siblings. Encouraged, optional.</summary>
        [Range(1, 30, ErrorMessage = "Birth order must be between 1 and 30.")]
        [Display(Name = "Birth order")]
        public int? BirthOrder { get; set; }

        /// <summary>Primary method of transportation. Encouraged, optional.</summary>
        [EnumDataType(typeof(TransportationMethod))]
        [Display(Name = "Primary method of transportation")]
        public TransportationMethod? PrimaryTransportation { get; set; }

        // ----- Encouraged fields: Education and Work Experience -----

        /// <summary>Whether the user is currently a student. Encouraged, optional.</summary>
        [Display(Name = "Currently a student")]
        public bool? IsCurrentlyStudent { get; set; }

        /// <summary>Field of study or primary educational area. Encouraged, optional.</summary>
        [StringLength(100, ErrorMessage = "Field of study cannot exceed 100 characters.")]
        [Display(Name = "Field of study")]
        public string? FieldOfStudy { get; set; }

        /// <summary>Whether the user has ever had a part-time job. Encouraged, optional.</summary>
        [Display(Name = "Has ever had a part-time job")]
        public bool? HasHadPartTimeJob { get; set; }

        /// <summary>Whether the user has ever had a full-time job. Encouraged, optional; drives
        /// manual cross-field validation against <see cref="YearsWorkedFullTime"/>.</summary>
        [Display(Name = "Has ever had a full-time job")]
        public bool? HasHadFullTimeJob { get; set; }

        /// <summary>Total years worked full-time. Validated manually in the controller against
        /// <see cref="HasHadFullTimeJob"/>, not with [Range], since the valid range depends on
        /// that other answer.</summary>
        [Display(Name = "Years worked full-time")]
        public int? YearsWorkedFullTime { get; set; }

        /// <summary>Whether the user is retired. Encouraged, optional.</summary>
        [Display(Name = "Retired")]
        public bool? IsRetired { get; set; }

        // ----- Encouraged fields: Technology and Personal Characteristics -----

        /// <summary>Primary computer operating system used. Encouraged, optional.</summary>
        [EnumDataType(typeof(OperatingSystemType))]
        [Display(Name = "Primary computer operating system")]
        public OperatingSystemType? PrimaryOperatingSystem { get; set; }

        /// <summary>Primary phone type used. Encouraged, optional.</summary>
        [EnumDataType(typeof(PhoneType))]
        [Display(Name = "Primary phone type")]
        public PhoneType? PrimaryPhoneType { get; set; }

        /// <summary>Whether the user considers themselves a gamer. Encouraged, optional.</summary>
        [Display(Name = "Gamer")]
        public bool? IsGamer { get; set; }

        /// <summary>The user's dominant hand. Encouraged, optional.</summary>
        [EnumDataType(typeof(Handedness))]
        [Display(Name = "Handedness")]
        public Handedness? Handedness { get; set; }

        // ----- Encouraged fields: Personality and Habits -----

        /// <summary>Morning person versus night person. Encouraged, optional.</summary>
        [EnumDataType(typeof(MorningNightPreference))]
        [Display(Name = "Morning or night person")]
        public MorningNightPreference? MorningOrNight { get; set; }

        /// <summary>General attitude toward risk. Encouraged, optional.</summary>
        [EnumDataType(typeof(RiskTolerance))]
        [Display(Name = "Risk tolerance")]
        public RiskTolerance? RiskTolerance { get; set; }

        /// <summary>Preferred planning style. Encouraged, optional.</summary>
        [EnumDataType(typeof(PlanningStyle))]
        [Display(Name = "Planning style")]
        public PlanningStyle? PlanningStyle { get; set; }

        // ----- Very optional / sensitive fields -----
        // Must never be required; enum choices include "Prefer not to answer" and
        // leaving the field blank must also be allowed.

        /// <summary>Self-described family financial situation while growing up. Very optional, sensitive.</summary>
        [EnumDataType(typeof(FinancialSituation))]
        [Display(Name = "Family financial situation while growing up")]
        public FinancialSituation? FamilyFinancialSituation { get; set; }

        /// <summary>Current relationship or marital status. Very optional, sensitive.</summary>
        [EnumDataType(typeof(RelationshipStatus))]
        [Display(Name = "Relationship or marital status")]
        public RelationshipStatus? RelationshipStatus { get; set; }

        /// <summary>Self-described gender. Very optional, sensitive.</summary>
        [EnumDataType(typeof(Gender))]
        [Display(Name = "Gender")]
        public Gender? Gender { get; set; }

        /// <summary>General self-described political leaning. Very optional, sensitive.</summary>
        [EnumDataType(typeof(PoliticalLeaning))]
        [Display(Name = "Political leaning")]
        public PoliticalLeaning? PoliticalLeaning { get; set; }
    }
}
