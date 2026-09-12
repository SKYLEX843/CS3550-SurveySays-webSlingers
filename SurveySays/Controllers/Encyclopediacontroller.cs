using Microsoft.AspNetCore.Mvc;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Hosts the site's "web encyclopedia" learning-exercise articles: standalone
    /// pages explaining ASP.NET Core MVC concepts using this project's own pages
    /// as running examples. These pages are not part of the Survey Says feature
    /// set itself, so they live in their own controller rather than HomeController.
    /// </summary>
    public class EncyclopediaController : Controller
    {
        /// <summary>
        /// Renders the article explaining how ASP.NET Core MVC processes an HTTP
        /// request from browser to rendered HTML response (moved here from
        /// HomeController.RequestFlow in the previous assignment).
        /// </summary>
        public IActionResult HttpCycle()
        {
            return View();
        }

        /// <summary>
        /// Renders the article "How Form Data Moves Through ASP.NET Core MVC,"
        /// explaining GET/POST, model binding, validation, and the Post-Redirect-Get
        /// pattern using the Demographics form as its example.
        /// </summary>
        public IActionResult FormProcessing()
        {
            return View();
        }
    }
}
