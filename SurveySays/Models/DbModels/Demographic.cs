// Daniel Endara Guarderas
// Prameswara Wardhana

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SurveySays.Data;
using SurveySays.Models.ViewModels;

namespace SurveySays.Models.DbModels
{
    public class Demographic
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        public int BirthYear { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Country { get; set; } = string.Empty;

        public EducationLevel EducationLevel { get; set; }

        public HairColor? HairColor { get; set; }

        [StringLength(100)]
        public string? Region { get; set; }

        public CommunityType? CommunityType { get; set; }

        public int? CountriesLivedIn { get; set; }

        public bool? IsPetPerson { get; set; }

        public int? NumberOfSiblings { get; set; }

        public BirthOrder? BirthOrder { get; set; }

        public TransportationMethod? PrimaryTransportation { get; set; }

        public bool? IsCurrentlyStudent { get; set; }

        public string? FieldOfStudy { get; set; }

        public bool? HasHadPartTimeJob { get; set; }

        public bool? HasHadFullTimeJob { get; set; }

        public int? YearsWorkedFullTime { get; set; }

        public bool? Retired { get; set; }

        public OperatingSystemType? ComputerOperatingSystem { get; set; }

        public PhoneType? PhoneType { get; set; }

        public bool? Gamer { get; set; }

        public Handedness? Handedness { get; set; }

        public MorningNightPreference? MorningNightPreference { get; set; }

        public RiskTolerance? RiskTolerance { get; set; }

        public PlanningStyle? PlanningStyle { get; set; }

        public FinancialSituation? FamilyFinancialSituation { get; set; }

        public RelationshipStatus? RelationshipStatus { get; set; }

        public Gender? Gender { get; set; }

        public PoliticalLeaning? PoliticalLeaning { get; set; }
    }
}