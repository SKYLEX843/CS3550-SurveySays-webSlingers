using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;
using SurveySays.Models;
using SurveySays.Models.ViewModels;
using SurveySays.Models.DbModels;

namespace SurveySays.Controllers
{
    public class GroceryController : Controller
    {
        private readonly ApplicationDbContext _db;

        public GroceryController(ApplicationDbContext db)
        {
            this._db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(new GroceryListViewModel
            {
                Items = await _db.GroceryItems
                    .AsNoTracking()
                    .OrderBy(item => item.Id)
                    .ToListAsync()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(GroceryListViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Items = await _db.GroceryItems
                    .AsNoTracking()
                    .OrderBy(item => item.Id)
                    .ToListAsync();
                return View(viewModel);
            }

            _db.GroceryItems.Add(new GroceryItem
            {
                Name = viewModel.NewItemName.Trim()
            });

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var groceryItem = await _db.GroceryItems.FindAsync(id);
            if (groceryItem is null)
            {
                return NotFound();
            }

            _db.GroceryItems.Remove(groceryItem);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}