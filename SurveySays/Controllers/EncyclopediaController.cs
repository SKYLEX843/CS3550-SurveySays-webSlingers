// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Mvc;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Handles the Survey Says encyclopedia pages.
    /// </summary>
    public class EncyclopediaController : Controller
    {
        /// <summary>
        /// Displays the encyclopedia article explaining the HTTP request
        /// and response cycle.
        /// </summary>
        /// <returns>The HTTP Cycle view.</returns>
        public IActionResult HttpCycle()
        {
            return View();
        }

        /// <summary>
        /// Displays the encyclopedia article explaining how form data moves
        /// through ASP.NET Core MVC.
        /// </summary>
        /// <returns>The Form Processing view.</returns>
        public IActionResult FormProcessing()
        {
            return View();
        }
    }
}