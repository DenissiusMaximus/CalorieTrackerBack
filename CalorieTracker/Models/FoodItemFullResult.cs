namespace CalorieTracker.Models
{
    public class FoodItemFullResult
    {
        public FoodItem FoodItem { get; set; } = null!;

        public Calorie? Calorie { get; set; }

        public Nutrient? Nutrient { get; set; }
    }
}
