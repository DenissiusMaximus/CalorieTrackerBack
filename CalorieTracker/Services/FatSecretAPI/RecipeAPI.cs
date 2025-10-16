namespace CalorieTracker.Services.FatSecretAPI
{
    public class RecipeAPI
    {
        public int Id { get; set; }

        public string RecipeName { get; set; } = null!;

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public decimal CalorieAmount { get; set; }

        public List<FoodAPI> FoodAPI { get; set; } = null!;
    }
}
