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
        var nutrient = await nutrientRepo.GetByFoodItemIdAsync(foodItem.Id);

        Nutrient nutr = new();
        if (nutrient?.Carbohydrates == null && calorie != null)
        {
            nutr = Utility.NutritionParser
                        .GetNutrientAmount(calorie.CalorieAmount);
        }
        
        calculatedNutritions.CalorieAmount = calorie?.CalorieAmount ??  Utility.NutritionParser
            .GetCalorieAmount(nutrient.Fat, nutrient.Protein, nutrient.Carbohydrates);


        calculatedNutritions.Carbohydrates = nutrient?.Carbohydrates ?? nutr.Carbohydrates;
        calculatedNutritions.Fat = nutrient?.Fat ?? nutr.Fat;
        calculatedNutritions.Protein = nutrient?.Protein ?? nutr.Protein;

        FoodItem = foodItem;
        Nutritions = calculatedNutritions;
        FoodEntryId = recipeEntryId;
        return this;
    }

    public FoodItem FoodItem { get; set; }
    public Nutritions Nutritions { get; set; }
    public int FoodEntryId { get; set; }
}