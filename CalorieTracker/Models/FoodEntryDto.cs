namespace CalorieTracker.Models;

public class FoodEntryDto
{
    public int MealEntryId { get; set; }
    public DateTime MealEntryConsumedAt { get; set; }
    public int FoodEntryId { get; set; }
    public decimal FoodEntryWeightGrams { get; set; }
    public int FoodItemId { get; set; }
    public int FoodItemUserId { get; set; }
    public string FoodItemName { get; set; }
    public int? FoodItemExternalId { get; set; }
    public DateTime FoodItemCreatedAt { get; set; }
    public decimal? NutritionCalorieAmount { get; set; }
    public decimal? NutritionFat { get; set; }
    public decimal? NutritionProtein { get; set; }
    public decimal? NutritionCarbohydrates { get; set; }
}