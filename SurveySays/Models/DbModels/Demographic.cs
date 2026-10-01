using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SurveySays.Data;
using SurveySays.Models.ViewModels;

namespace SurveySays.Models.DbModels
{
    public class Demographic
    {
        public int Id { get; set; }

        // Foreign key to the owning user. Required — every demographic
        // record belongs to exactly one user.
        [Required]
        public string UserId { get; set; } = string.Empty;

        // Navigation property — lets EF Core (and your code) go from a
        // Demographic back to its owning ApplicationUser.
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        public int BirthYear { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Country { get; set; } = string.Empty;

        public EducationLevel EducationLevel { get; set; }

        public bool? HasHadFullTimeJob { get; set; }
        public int? YearsWorkedFullTime { get; set; }

        public HairColor? HairColor { get; set; }

        // ... copy over the rest of your existing optional/encouraged
        // fields from DemographicViewModel the same way: same property
        // name and type, just without the [Display]/validation attributes
        // (those stay on the ViewModel, not here).
    }
}