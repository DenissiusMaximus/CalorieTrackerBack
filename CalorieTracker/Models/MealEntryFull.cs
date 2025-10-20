namespace CalorieTracker.Models;

public class MealEntryFull
{
    public MealEntry? MealEntry { get; set; }
    public List<FoodItem>? FoodItems { get; set; }
    public List<Recipe>? Recipes { get; set; }
    
}