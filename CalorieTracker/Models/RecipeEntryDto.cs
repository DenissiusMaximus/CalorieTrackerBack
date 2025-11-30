namespace CalorieTracker.Models;

public class RecipeEntryDto
{
    public int MealEntryId { get; set; }
    public DateTime MealEntryConsumedAt { get; set; }
    public int RecipeEntryId { get; set; }
    public decimal RecipeEntryWeightGrams { get; set; }
    public int RecipeId { get; set; }
    public string RecipeName { get; set; } = string.Empty;
    public string? RecipeDescription { get; set; }
    public DateTime RecipeCreatedAt { get; set; }
    public int RecipeUserId { get; set; }
    public int IngredientId { get; set; }
    public decimal IngredientWeightGrams { get; set; }
    public int FoodItemId { get; set; }
    public string FoodItemName { get; set; }
    public int? FoodItemExternalId { get; set; }
    public DateTime? FoodItemCreatedAt { get; set; }
    public decimal? NutritionCalorieAmount { get; set; }
    public decimal? NutritionFat { get; set; }
    public decimal? NutritionProtein { get; set; }
    public decimal? NutritionCarbohydrates { get; set; }
}