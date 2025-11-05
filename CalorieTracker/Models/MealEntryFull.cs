namespace CalorieTracker.Models;

public class MealEntryFull
{
    public MealType? MealType { get; set; }
    
    public Nutritions Nutritions { get; set; }
    public List<FoodItem>? FoodItems { get; set; }
    public List<Recipe>? Recipes { get; set; }
    public DateTime? ConsumedAt { get; set; }
    
}