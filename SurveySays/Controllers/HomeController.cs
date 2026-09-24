// Daniel Endara Guarderas
// Prameswara Wardhana

using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveySays.Models;

namespace SurveySays.Controllers;

/// <summary>
/// Controller responsible for the Survey Says Home, About, and Privacy pages.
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
    /// Requires the user to be logged in.
    /// </summary>
    /// <returns>The About view.</returns>
    [Authorize]
    public IActionResult About()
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