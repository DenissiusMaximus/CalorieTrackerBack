using System.Data;
using CalorieTracker.Repositories;
using CalorieTracker.Repositories.Nutrition;

namespace CalorieTracker.Models;

public class MealEntryFoodItem
{
    public async Task<MealEntryFoodItem> CreateModel(IDbConnection db, FoodItem foodItem, int recipeEntryId)
    {
        var calorieRepo = new CalorieRepository(db);
        var nutrientRepo = new NutrientRepository(db);
        
        Nutritions calculatedNutritions = new();

        var calorie = await calorieRepo.GetByFoodItemIdAsync(foodItem.Id);
        calculatedNutritions.CalorieAmount = calorie?.CalorieAmount ?? 0;
        
        var nutrient = await nutrientRepo.GetByFoodItemIdAsync(foodItem.Id);
        calculatedNutritions.Carbohydrates = nutrient?.Carbohydrates ?? 0;
        calculatedNutritions.Fat = nutrient?.Fat ?? 0;
        calculatedNutritions.Protein = nutrient?.Protein ?? 0;
        
        FoodItem = foodItem;
        Nutritions = calculatedNutritions;
        FoodEntryId = recipeEntryId;

        return this;
    }
    
    public FoodItem FoodItem { get; set; }
    public Nutritions Nutritions { get; set; }
    public int FoodEntryId { get; set; }
}