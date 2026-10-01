// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;

namespace SurveySays.Models.ViewModels
{
    /// <summary>
    /// Represents the type of community where the respondent currently lives.
    /// </summary>
    public enum CommunityType
    {
        Urban,
        Suburban,
        Rural
    }

    /// <summary>
    /// Represents the respondent's highest completed education level.
    /// </summary>
    public enum EducationLevel
    {
        [Display(Name = "High school")]
        HighSchool,

        [Display(Name = "Some college")]
        SomeCollege,

        [Display(Name = "Associate degree")]
        AssociateDegree,

        [Display(Name = "Bachelor's degree")]
        BachelorsDegree,

        [Display(Name = "Graduate degree")]
        GraduateDegree
    }

    /// <summary>
    /// Represents the respondent's birth order.
    /// </summary>
    public enum BirthOrder
    {
        [Display(Name = "Only child")]
        OnlyChild,

        Oldest,
        Middle,
        Youngest
    }

    /// <summary>
    /// Represents the respondent's primary method of transportation.
    /// </summary>
    public enum TransportationMethod
    {
        Car,

        [Display(Name = "Public transit")]
        PublicTransit,

        Bicycle,
        Walking,
        Other
    }

    /// <summary>
    /// Represents the respondent's primary computer operating system.
    /// </summary>
    public enum OperatingSystemType
    {
        Windows,

        [Display(Name = "macOS")]
        MacOS,

        Linux,

        [Display(Name = "Chrome OS")]
        ChromeOS,

        Other
    }

    /// <summary>
    /// Represents the respondent's primary phone type.
    /// </summary>
    public enum PhoneType
    {
        Android,

        [Display(Name = "iPhone")]
        IPhone,

        Other
    }

    /// <summary>
    /// Represents the respondent's handedness.
    /// </summary>
    public enum Handedness
    {
        Left,
        Right,
        Ambidextrous
    }

    /// <summary>
    /// Represents whether the respondent identifies more as a morning
    /// person or a night person.
    /// </summary>
    public enum MorningNightPreference
    {
        Morning,
        Night,
        Neither
    }

    /// <summary>
    /// Represents the respondent's general risk tolerance.
    /// </summary>
    public enum RiskTolerance
    {
        Low,
        Moderate,
        High
    }

    /// <summary>
    /// Represents the respondent's general planning style.
    /// </summary>
    public enum PlanningStyle
    {
        Planner,
        Flexible,
        Spontaneous
    }

    /// <summary>
    /// Represents the respondent's family financial situation while growing up.
    /// </summary>
    public enum FinancialSituation
    {
        Struggling,
        Comfortable,

        [Display(Name = "Well off")]
        WellOff,

        [Display(Name = "Prefer not to answer")]
        PreferNotToAnswer
    }

    /// <summary>
    /// Represents the respondent's relationship or marital status.
    /// </summary>
    public enum RelationshipStatus
    {
        Single,

        [Display(Name = "In a relationship")]
        InRelationship,

        Married,
        Divorced,
        Widowed,

        [Display(Name = "Prefer not to answer")]
        PreferNotToAnswer
    }

    /// <summary>
    /// Represents the respondent's gender.
    /// </summary>
    public enum Gender
    {
        Male,
        Female,

        [Display(Name = "Non-binary")]
        NonBinary,

        Other,

        [Display(Name = "Prefer not to answer")]
        PreferNotToAnswer
    }

    /// <summary>
    /// Represents the respondent's general political leaning.
    /// </summary>
    public enum PoliticalLeaning
    {
        Liberal,
        Moderate,
        Conservative,
        Other,

        [Display(Name = "Prefer not to answer")]
        PreferNotToAnswer
    }
        /// <summary>
    /// Represents the respondent's hair color.
    /// </summary>
    public enum HairColor
    {
        Black,
        Brown,
        Blonde,
        Red,
        Gray,

        [Display(Name = "White")]
        White,

        Other
    }
}