using System.Data;
using CalorieTracker.Repositories;
using CalorieTracker.Repositories.Nutrition;

namespace CalorieTracker.Models;

public class MealEntryRecipe
{
    public async Task<MealEntryRecipe> CreateModel(IDbConnection db, Recipe recipe, int recipeEntryId)
    {
        var calorieRepo = new CalorieRepository(db);
        var nutrientRepo = new NutrientRepository(db);
        var recipeRepo = new RecipeRepository(db);
        var foodItemRepo = new FoodItemRepository(db);

        List<FoodItem> allFoodItems = new(5);
        
        var ingridients = await recipeRepo.GetIngridientsAsync(recipe.Id);
        if (ingridients.Any())
        {
            foreach (var ingridient in ingridients)
            {
                var foodItem = await foodItemRepo.GetByIdAsync(ingridient.FoodItemId);
                if (foodItem is not null)
                {
                    allFoodItems.Add(foodItem);
                }
            }
        }

        Nutritions calculatedNutritions = new();
        
        foreach (var item in allFoodItems)
        {
            var calorie = await calorieRepo.GetByFoodItemIdAsync(item.Id);
            var nutrient = await nutrientRepo.GetByFoodItemIdAsync(item.Id);

            Nutrient nutr = new();
            if (nutrient?.Carbohydrates == null && calorie != null)
            {
                nutr = Utility.NutritionParser
                            .GetNutrientAmount(calorie.CalorieAmount);
            }
            calculatedNutritions.CalorieAmount = calorie?.CalorieAmount ?? Utility.NutritionParser
                .GetCalorieAmount(calculatedNutritions.Fat, calculatedNutritions.Fat, calculatedNutritions.Carbohydrates);

            calculatedNutritions.Carbohydrates = nutrient?.Carbohydrates ?? nutr.Carbohydrates;
            calculatedNutritions.Fat = nutrient?.Fat ?? nutr.Fat;
            calculatedNutritions.Protein = nutrient?.Protein ?? nutr.Protein;
        }
        
        
        
        Recipe = recipe;
        Nutritions = calculatedNutritions;
        RecipeEntryId = recipeEntryId;

        return this;
    }
    
    public Recipe Recipe { get; set; }
    public Nutritions Nutritions { get; set; }
    public int RecipeEntryId { get; set; }
}