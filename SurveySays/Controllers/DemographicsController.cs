// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveySays.Models.ViewModels;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Handles displaying, editing, validating, and temporarily storing
    /// demographic information. Admins can view and edit; students can only view.
    /// </summary>
    public class DemographicsController : Controller
    {
        /// <summary>
        /// Temporarily stores the most recently saved demographic information.
        /// The value is lost when the application restarts.
        /// </summary>
        private static DemographicViewModel? currentDemographic;

        /// <summary>
        /// Displays the currently saved demographic information.
        /// </summary>
        /// <returns>The demographics Index view.</returns>
        [Authorize(Roles = "admin,student")]
        [HttpGet]
        public IActionResult Index()
        {
            return View(currentDemographic);
        }

        /// <summary>
        /// Displays the demographics Edit form using saved information when
        /// available, or a new empty ViewModel otherwise. Admins only.
        /// </summary>
        /// <returns>The demographics Edit view.</returns>
        [Authorize(Roles = "admin")]
        [HttpGet]
        public IActionResult Edit()
        {
            return View(currentDemographic ?? new DemographicViewModel());
        }

        /// <summary>
        /// Processes submitted demographic information, performs the required
        /// manual validation, saves valid information, and redirects to Index.
        /// Admins only.
        /// </summary>
        /// <param name="model">The demographic information submitted by the user.</param>
        /// <returns>
        /// The Edit view when validation fails; otherwise, a redirect to Index.
        /// </returns>
        [Authorize(Roles = "admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DemographicViewModel model)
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

            currentDemographic = model;
            return RedirectToAction(nameof(Index));
        }
    }
}