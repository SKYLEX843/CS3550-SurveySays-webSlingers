using System.ComponentModel.DataAnnotations;
using SurveySays.Models.DbModels;

namespace SurveySays.Models.ViewModels
{
    /// <summary>
    /// ViewModel for the grocery list page: the current items to display,
    /// plus the bound field for adding a new one.
    /// </summary>
    public class GroceryListViewModel
    {
        [Display(Name = "New grocery item")]
        [Required(ErrorMessage = "Please enter a grocery item.")]
        public string NewItemName { get; set; } = string.Empty;

        public IReadOnlyList<GroceryItem> Items { get; set; } = [];
    }
}