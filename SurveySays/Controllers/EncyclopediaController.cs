// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace SurveySays.Controllers
{

    /// <summary>
    /// Handles the Survey Says encyclopedia pages. Accessible to any
    /// authenticated user.
    /// </summary>
    [Authorize]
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

        /// <summary>
        /// Displays the encyclopedia article explaining CSS, dark mode,
        /// responsive layout, and accessibility.
        /// </summary>
        /// <returns>The CSS and Layout view.</returns>
        public IActionResult CssLayout()
        {
            return View();
        }

        /// <summary>
        /// Displays the Spin and Spell game dashboard as plain, unstyled
        /// HTML (the starting point for the CSS assignment).
        /// </summary>
        /// <returns>The Spin and Spell starter view.</returns>
        public IActionResult SpinOrSpellStarter()
        {
            return View();
        }

        /// <summary>
        /// Displays the Spin and Spell dashboard styled with manual CSS
        /// only (colors, fonts, spacing), without Grid or Flexbox layout.
        /// </summary>
        /// <returns>The style-only Spin and Spell view.</returns>
        public IActionResult SpinOrSpellStyleOnly()
        {
            return View();
        }

        /// <summary>
        /// Displays the completed Spin and Spell dashboard, using CSS Grid
        /// and Flexbox to respond to phone, tablet, desktop, and widescreen
        /// displays.
        /// </summary>
        /// <returns>The responsive Spin and Spell view.</returns>
        public IActionResult SpinOrSpell()
        {
            return View();
        }

        public IActionResult Migrations() => View();

        public IActionResult DomJavaScript() => View();

        /// <summary>
        /// Displays the encyclopedia article explaining ASP.NET Core
        /// APIs, JSON responses, HTTP requests, and authorization.
        /// </summary>
        /// <returns>The ASP.NET Core APIs and JSON view.</returns>
        public IActionResult ApiJson()
        {
            return View();
        }

        /// <summary>
        /// Displays the encyclopedia article explaining JavaScript,
        /// the Fetch API, asynchronous requests, and Chart.js.
        /// </summary>
        /// <returns>The JavaScript and Chart.js encyclopedia view.</returns>
        public IActionResult JavaScriptChartJs()
        {
            return View();
        }
    }
}
