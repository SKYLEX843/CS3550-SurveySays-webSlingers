// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Identity;
using SurveySays.Models.DbModels;

namespace SurveySays.Data;

public class ApplicationUser : IdentityUser
{
    public Demographic? Demographic { get; set; }

}