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

        var items = new List<AdminUserListItemViewModel>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);

            items.Add(new AdminUserListItemViewModel
            {
                Id = user.Id,
                Email = user.Email ?? "(no email)",
                Roles = roles.Count > 0
                    ? string.Join(", ", roles)
                    : "(none)"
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