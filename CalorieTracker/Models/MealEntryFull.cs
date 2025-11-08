namespace CalorieTracker.Models;

public class MealEntryFull
{
    public MealType? MealType { get; set; }
    
    public Nutritions Nutritions { get; set; }
    public List<MealEntryFoodItem>? FoodItems { get; set; }
    public List<MealEntryRecipe>? Recipes { get; set; }
    public DateTime? ConsumedAt { get; set; }
    
}