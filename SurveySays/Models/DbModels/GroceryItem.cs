using System.ComponentModel.DataAnnotations;

namespace SurveySays.Models.DbModels
{
    public class GroceryItem
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
    }
}