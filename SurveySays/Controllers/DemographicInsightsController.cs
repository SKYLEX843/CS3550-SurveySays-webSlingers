// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveySays.Data;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Handles the administrator-only Demographic Insights page.
    /// The page uses JavaScript to request aggregate data from
    /// separate API endpoints.
    /// </summary>
    [Authorize(Roles = RoleNames.Admin)]
    public class DemographicInsightsController : Controller
    {
        /// <summary>
        /// Displays the Demographic Insights dashboard.
        /// </summary>
        /// <returns>The Demographic Insights view.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}