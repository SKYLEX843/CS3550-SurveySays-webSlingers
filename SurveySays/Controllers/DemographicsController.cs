using Microsoft.AspNetCore.Mvc;
using SurveySays.Models;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Handles display and editing of a single user's demographic information.
    /// Data is held in a static field as a stand-in for a database; it is shared
    /// across all users of the running application and is lost on restart.
    /// </summary>
    public class DemographicsController : Controller
    {
        /// <summary>Temporary in-memory storage for the saved demographics, standing in for a database.</summary>
        private static Demographics? savedDemographics;

        /// <summary>
        /// Displays the saved demographics, or a message inviting the user to add
        /// information if none has been saved yet.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            return View(savedDemographics);
        }

        /// <summary>
        /// Displays the edit form, pre-populated with previously saved answers if any exist.
        /// </summary>
        [HttpGet]
        public IActionResult Edit()
        {
            return View(savedDemographics ?? new Demographics());
        }

        /// <summary>
        /// Receives submitted demographic answers, validates them (including the
        /// cross-field employment-history rule), and either redisplays the form
        /// with errors or saves the data and redirects to <see cref="Index"/>.
        /// </summary>
        /// <param name="demographics">The submitted form data, bound from the POST body.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Demographics demographics)
        {
            // Cross-field validation: a "no" to full-time employment history
            // contradicts a positive number of years worked full-time.
            if (demographics.HasHadFullTimeJob == false &&
                demographics.YearsWorkedFullTime > 0)
            {
                ModelState.AddModelError(
                    nameof(demographics.YearsWorkedFullTime),
                    "Years worked full-time must be 0 if you have never had a full-time job.");
            }

            if (!ModelState.IsValid)
            {
                // Redisplay the form with the user's entries and validation errors.
                return View(demographics);
            }

            savedDemographics = demographics;
            return RedirectToAction(nameof(Index));
        }
    }
}