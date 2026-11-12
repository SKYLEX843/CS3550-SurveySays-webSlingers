// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;
using SurveySays.Models.ViewModels;

namespace SurveySays.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminController : Controller
{
    private readonly SignInManager<ApplicationUser> signInManager;
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> userManager;

    public AdminController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        this.db = db;
        this.userManager = userManager;
        this.signInManager = signInManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await db.Users
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .ToListAsync();

        // Two small GROUP BY queries give each user's number of survey
        // answers and Ordering Game totals, so the table has numeric
        // columns to sort on in the browser.
        var responseCounts = (await db.Responses
                .AsNoTracking()
                .GroupBy(r => r.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToListAsync())
            .ToDictionary(x => x.UserId, x => x.Count);

        var gameTotals = (await db.GameAttempts
                .AsNoTracking()
                .GroupBy(a => a.PlayerId)
                .Select(g => new { PlayerId = g.Key, Games = g.Count(), Score = g.Sum(a => a.Score) })
                .ToListAsync())
            .ToDictionary(x => x.PlayerId);

        var items = new List<AdminUserRowViewModel>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            gameTotals.TryGetValue(user.Id, out var games);

            items.Add(new AdminUserRowViewModel
            {
                Id = user.Id,
                Email = user.Email ?? "(no email)",
                Roles = roles.Count > 0
                    ? string.Join(", ", roles)
                    : "(none)",
                ResponseCount = responseCounts.GetValueOrDefault(user.Id),
                GamesPlayed = games?.Games ?? 0,
                TotalScore = games?.Score ?? 0,
            });
        }

        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetDatabase()
    {
        await db.Database.EnsureDeletedAsync();
        await DbInitializerAndSeeder.SeedAsync(HttpContext.RequestServices);

        await signInManager.SignOutAsync();

        return RedirectToAction("Index", "Home");
    }
}