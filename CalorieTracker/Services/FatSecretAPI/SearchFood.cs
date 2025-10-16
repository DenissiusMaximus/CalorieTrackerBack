namespace CalorieTracker.Services.FatSecretAPI
{
    public class SearchFood
    {
        public int Id { get; set; }

        public string FoodName { get; set; } = null!;

        public string ImageUrl { get; set; } = null!;

        public decimal CalorieAmount { get; set; }
    }
}
