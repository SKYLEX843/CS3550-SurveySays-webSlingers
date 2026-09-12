using Microsoft.AspNetCore.Mvc;
using SurveySays.Models.ViewModels;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Handles display and editing of a single user's demographic information.
    /// Data is held in a static field as a temporary stand-in for a database;
    /// it is shared across all users of the running application and is lost
    /// on restart. This will be replaced with real database storage later in
    /// the course.
    /// </summary>
    public class DemographicsController : Controller
    {
        /// <summary>
        /// Temporary in-memory storage for the most recently saved demographic
        /// record, standing in for a database. Only one record is stored: a
        /// new save overwrites the previous one, and the value disappears
        /// when the application restarts.
        /// </summary>
        private static DemographicViewModel? currentDemographic;

        /// <summary>
        /// Displays the currently saved demographic information, or a message
        /// inviting the user to add information if none has been saved yet.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            return View(currentDemographic);
        }

        /// <summary>
        /// Displays the edit form, pre-populated with previously saved answers
        /// if any exist, or an empty model if this is the first submission.
        /// </summary>
        [HttpGet]
        public IActionResult Edit()
        {
            return View(currentDemographic ?? new DemographicViewModel());
        }

        /// <summary>
        /// Receives submitted demographic answers, performs manual validation
        /// for BirthYear and the HasHadFullTimeJob/YearsWorkedFullTime
        /// relationship, checks all remaining attribute-based validation, and
        /// either redisplays the form with errors or saves the data and
        /// redirects to <see cref="Index"/> (Post-Redirect-Get).
        /// </summary>
        /// <param name="demographic">The submitted form data, bound from the POST body.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DemographicViewModel demographic)
        {
            // --- Manual validation: Birth Year ---
            // Not decorated with [Required]/[Range] on the ViewModel on purpose;
            // validated here so we practice writing this logic by hand.
            int currentYear = DateTime.Now.Year;
            if (demographic.BirthYear is null)
            {
                ModelState.AddModelError(
                    nameof(demographic.BirthYear),
                    "Please enter your birth year.");
            }
            else if (demographic.BirthYear < 1900 || demographic.BirthYear > currentYear)
            {
                ModelState.AddModelError(
                    nameof(demographic.BirthYear),
                    $"Birth year must be between 1900 and {currentYear}.");
            }

            // --- Manual validation: HasHadFullTimeJob / YearsWorkedFullTime relationship ---
            if (demographic.HasHadFullTimeJob == true)
            {
                // Job history is "yes": years worked is required and must be 0-80.
                if (demographic.YearsWorkedFullTime is null)
                {
                    ModelState.AddModelError(
                        nameof(demographic.YearsWorkedFullTime),
                        "Please enter the number of years you have worked full-time.");
                }
                else if (demographic.YearsWorkedFullTime < 0 || demographic.YearsWorkedFullTime > 80)
                {
                    ModelState.AddModelError(
                        nameof(demographic.YearsWorkedFullTime),
                        "Years worked full-time must be between 0 and 80.");
                }
            }
            else
            {
                // Job history is "no" or left unanswered: years worked must be blank.
                if (demographic.YearsWorkedFullTime is not null)
                {
                    ModelState.AddModelError(
                        nameof(demographic.YearsWorkedFullTime),
                        "Years worked full-time must be left blank unless you have had a full-time job.");
                }
            }

            if (!ModelState.IsValid)
            {
                // Redisplay the form with the user's entries and validation errors.
                return View(demographic);
            }

            currentDemographic = demographic;
            return RedirectToAction(nameof(Index));
        }
    }
}
