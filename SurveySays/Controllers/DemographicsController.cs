// Daniel Endara Guarderas
// Prameswara Wardhana

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;
using SurveySays.Models.DbModels;
using SurveySays.Models.ViewModels;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Handles displaying, editing, validating, and persisting the
    /// signed-in user's own demographic information. Every authenticated
    /// user may view and edit only their own record; no user can read or
    /// modify another user's demographic data through this controller.
    /// </summary>
    [Authorize]
    public class DemographicsController : Controller
    {
        /// <summary>
        /// The database context used to read and persist demographic
        /// records.
        /// </summary>
        private readonly ApplicationDbContext db;

        /// <summary>
        /// Initializes a new instance of the <see cref="DemographicsController"/> class.
        /// </summary>
        /// <param name="db">The application's database context, supplied via dependency injection.</param>
        public DemographicsController(ApplicationDbContext db)
        {
            this.db = db;
        }

        /// <summary>
        /// Gets the Id of the currently signed-in user, taken from their
        /// authentication claims. This value is never supplied by the
        /// client and cannot be tampered with through the form or URL.
        /// </summary>
        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        /// <summary>
        /// Displays the signed-in user's own saved demographic information,
        /// or an empty ViewModel when no record exists yet.
        /// </summary>
        /// <returns>The demographics Index view.</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            Demographic? demographic = await db.Demographics
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.UserId == CurrentUserId);

            DemographicViewModel model = demographic is null
                ? new DemographicViewModel()
                : MapToViewModel(demographic);

            return View(model);
        }

        /// <summary>
        /// Displays the demographics Edit form using the signed-in user's
        /// saved information when available, or a new empty ViewModel
        /// otherwise.
        /// </summary>
        /// <returns>The demographics Edit view.</returns>
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            Demographic? demographic = await db.Demographics
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.UserId == CurrentUserId);

            DemographicViewModel model = demographic is null
                ? new DemographicViewModel()
                : MapToViewModel(demographic);

            return View(model);
        }

        /// <summary>
        /// Processes submitted demographic information, performs the
        /// required manual validation, and saves valid information to the
        /// signed-in user's own database record, creating it if it does
        /// not already exist, then redirects to Index.
        /// </summary>
        /// <param name="model">The demographic information submitted by the user.</param>
        /// <returns>
        /// The Edit view when validation fails; otherwise, a redirect to Index.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DemographicViewModel model)
        {
            if (model.BirthYear == null)
            {
                ModelState.AddModelError(
                    nameof(model.BirthYear),
                    "Please enter your birth year.");
            }
            else if (model.BirthYear < 1900 ||
                     model.BirthYear > DateTime.Now.Year)
            {
                ModelState.AddModelError(
                    nameof(model.BirthYear),
                    $"Birth year must be between 1900 and {DateTime.Now.Year}.");
            }

            if (model.HasHadFullTimeJob == true)
            {
                if (model.YearsWorkedFullTime == null)
                {
                    ModelState.AddModelError(
                        nameof(model.YearsWorkedFullTime),
                        "Please enter the number of years you have worked full-time.");
                }
                else if (model.YearsWorkedFullTime < 0 ||
                         model.YearsWorkedFullTime > 80)
                {
                    ModelState.AddModelError(
                        nameof(model.YearsWorkedFullTime),
                        "Years worked full-time must be between 0 and 80.");
                }
            }
            else if (model.YearsWorkedFullTime != null)
            {
                ModelState.AddModelError(
                    nameof(model.YearsWorkedFullTime),
                    "Years worked full-time must be blank if you have not had a full-time job.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Demographic? demographic = await db.Demographics
                .FirstOrDefaultAsync(d => d.UserId == CurrentUserId);

            if (demographic is null)
            {
                demographic = new Demographic { UserId = CurrentUserId };
                db.Demographics.Add(demographic);
            }

            MapToEntity(model, demographic);

            await db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Copies persisted demographic data from a database entity into a
        /// new ViewModel suitable for display or editing in a form.
        /// </summary>
        /// <param name="demographic">The database entity to read from.</param>
        /// <returns>A populated <see cref="DemographicViewModel"/>.</returns>
        private static DemographicViewModel MapToViewModel(Demographic demographic)
        {
            return new DemographicViewModel
            {
                BirthYear = demographic.BirthYear,
                Country = demographic.Country,
                EducationLevel = demographic.EducationLevel,
                HairColor = demographic.HairColor,
                Region = demographic.Region,
                CommunityType = demographic.CommunityType,
                CountriesLivedIn = demographic.CountriesLivedIn,
                IsPetPerson = demographic.IsPetPerson,
                NumberOfSiblings = demographic.NumberOfSiblings,
                BirthOrder = demographic.BirthOrder,
                PrimaryTransportation = demographic.PrimaryTransportation,
                IsCurrentlyStudent = demographic.IsCurrentlyStudent,
                FieldOfStudy = demographic.FieldOfStudy,
                HasHadPartTimeJob = demographic.HasHadPartTimeJob,
                HasHadFullTimeJob = demographic.HasHadFullTimeJob,
                YearsWorkedFullTime = demographic.YearsWorkedFullTime,
                Retired = demographic.Retired,
                ComputerOperatingSystem = demographic.ComputerOperatingSystem,
                PhoneType = demographic.PhoneType,
                Gamer = demographic.Gamer,
                Handedness = demographic.Handedness,
                MorningNightPreference = demographic.MorningNightPreference,
                RiskTolerance = demographic.RiskTolerance,
                PlanningStyle = demographic.PlanningStyle,
                FamilyFinancialSituation = demographic.FamilyFinancialSituation,
                RelationshipStatus = demographic.RelationshipStatus,
                Gender = demographic.Gender,
                PoliticalLeaning = demographic.PoliticalLeaning,
            };
        }

        /// <summary>
        /// Copies submitted ViewModel data onto a database entity so it can
        /// be persisted. The entity's Id and UserId are never overwritten
        /// by this method, preserving record ownership.
        /// </summary>
        /// <param name="model">The ViewModel submitted by the user.</param>
        /// <param name="demographic">The database entity to update in place.</param>
        private static void MapToEntity(DemographicViewModel model, Demographic demographic)
        {
            demographic.BirthYear = model.BirthYear ?? 0;
            demographic.Country = model.Country ?? string.Empty;
            demographic.EducationLevel = model.EducationLevel ?? default;
            demographic.HairColor = model.HairColor;
            demographic.Region = model.Region;
            demographic.CommunityType = model.CommunityType;
            demographic.CountriesLivedIn = model.CountriesLivedIn;
            demographic.IsPetPerson = model.IsPetPerson;
            demographic.NumberOfSiblings = model.NumberOfSiblings;
            demographic.BirthOrder = model.BirthOrder;
            demographic.PrimaryTransportation = model.PrimaryTransportation;
            demographic.IsCurrentlyStudent = model.IsCurrentlyStudent;
            demographic.FieldOfStudy = model.FieldOfStudy;
            demographic.HasHadPartTimeJob = model.HasHadPartTimeJob;
            demographic.HasHadFullTimeJob = model.HasHadFullTimeJob;
            demographic.YearsWorkedFullTime = model.YearsWorkedFullTime;
            demographic.Retired = model.Retired;
            demographic.ComputerOperatingSystem = model.ComputerOperatingSystem;
            demographic.PhoneType = model.PhoneType;
            demographic.Gamer = model.Gamer;
            demographic.Handedness = model.Handedness;
            demographic.MorningNightPreference = model.MorningNightPreference;
            demographic.RiskTolerance = model.RiskTolerance;
            demographic.PlanningStyle = model.PlanningStyle;
            demographic.FamilyFinancialSituation = model.FamilyFinancialSituation;
            demographic.RelationshipStatus = model.RelationshipStatus;
            demographic.Gender = model.Gender;
            demographic.PoliticalLeaning = model.PoliticalLeaning;
        }
        /// <summary>
        /// Displays a specific user's saved demographic information in a
        /// read-only view. Available only to administrators, so they can
        /// review demographics for any user without editing them.
        /// </summary>
        /// <param name="userId">The Id of the user whose demographics to view.</param>
        /// <returns>The read-only ViewUser view, or NotFound if the user has no record.</returns>
        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<IActionResult> ViewUser(string userId)
        {
            Demographic? demographic = await db.Demographics
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (demographic is null)
            {
                return NotFound();
            }

            return View(MapToViewModel(demographic));
        }
    }

}