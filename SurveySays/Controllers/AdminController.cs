using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;
using SurveySays.Models.ViewModels;

namespace SurveySays.Controllers;

[Authorize(Roles = "admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> userManager;

    public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        this.db = db;
        this.userManager = userManager;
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
                Roles = roles.Count > 0 ? string.Join(", ", roles) : "(none)"
            });
        }

        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetDatabase()
    {
        // Clear content tables first. Questions.ReviewerId is a non-cascading
        // foreign key to AspNetUsers, so it must be cleared before users are
        // deleted, or the delete below will fail.
        db.Questions.RemoveRange(db.Questions);
        db.Demographics.RemoveRange(db.Demographics);
        db.GroceryItems.RemoveRange(db.GroceryItems);
        await db.SaveChangesAsync();

        // Deleting users cascades to their roles, claims, logins, and tokens
        // at the database level.
        db.Users.RemoveRange(db.Users);
        await db.SaveChangesAsync();

        // Reseed roles, the default accounts, and the sample questions.
        await DbInitializerAndSeeder.SeedAsync(HttpContext.RequestServices);

        TempData["StatusMessage"] = "Database reset and reseeded successfully.";
        return RedirectToAction(nameof(Index));
    }
}