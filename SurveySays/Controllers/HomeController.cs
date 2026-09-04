using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SurveySays.Models;

namespace SurveySays.Controllers;

/// <summary>
/// Controller responsible for the Survey Says static informational pages
/// (Home, About, and the Request Flow learning-exercise page).
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    /// Renders the application's home page, introducing Survey Says to new users.
    /// </summary>
    /// <returns>The Home view.</returns>
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>
    /// Renders the About page describing the development team and project vision.
    /// </summary>
    /// <returns>The About view.</returns>
    public IActionResult About()
    {
        return View();
    }

    /// <summary>
    /// Renders an info page explaining how ASP.NET Core MVC processes an
    /// HTTP request from the browser to rendered the HTML response.
    /// </summary>
    /// <returns>The RequestFlow view.</returns>
    public IActionResult RequestFlow()
    {
        return View();
    }

    /// <summary>
    /// Renders the site's privacy policy page.
    /// </summary>
    /// <returns>The Privacy view.</returns>
    public IActionResult Privacy()
    {
        return View();
    }
}
