// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Handles the Survey Says encyclopedia pages. Accessible to students and
    /// admins only.
    /// </summary>
    [Authorize(Roles = "admin,student")]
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

        /// <summary>
        /// Displays the encyclopedia article explaining how a web request
        /// travels from the browser to the deployed ASP.NET Core application
        /// and back.
        /// </summary>
        /// <returns>The Request Lifecycle view.</returns>
        public IActionResult RequestLifecycle()
        {
            return View();
        }

        /// <summary>
        /// Displays the encyclopedia article overviewing the steps to
        /// publish and deploy the application to a production server.
        /// </summary>
        /// <returns>The Publishing Overview view.</returns>
        public IActionResult PublishingOverview()
        {
            return View();
        }
        
        /// <summary>
        /// Displays the encyclopedia article explaining authentication,
        /// authorization, and ASP.NET Core Identity.
        /// </summary>
        /// <returns>The Authentication and Authorization view.</returns>
        public IActionResult AuthenticationAuthorization()
        {
            return View();
        }
    }
}