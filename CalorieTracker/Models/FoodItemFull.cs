using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Models
{
    public class FoodItemFull
    {
        [Required(ErrorMessage = "The name of food is required")]
        [MaxLength(255)]
        public string Name { get; set; } = null!;

        [BindNever]
        public int UserId { get; set; }

        public int? ExternalId { get; set; }

        public decimal? CalorieAmount { get; set; }

        public decimal? Fat { get; set; }

        public decimal? Protein { get; set; }

        public decimal? Carbohydrates { get; set; }
    }
}
