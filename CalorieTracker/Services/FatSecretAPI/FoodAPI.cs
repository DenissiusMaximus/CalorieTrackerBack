using CalorieTracker.Models;

namespace CalorieTracker.Services.FatSecretAPI
{
    public class FoodAPI
    {
        public int Id { get; set; }

        public string FoodName { get; set; } = null!;

        public string? ImageUrl { get; set; }

        public Nutritions Nutrition { get; set; }
    }
}
