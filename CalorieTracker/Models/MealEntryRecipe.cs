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
            calculatedNutritions.CalorieAmount += calorie?.CalorieAmount ?? 0;
            calculatedNutritions.Carbohydrates += nutrient?.Carbohydrates ?? 0;
            calculatedNutritions.Fat += nutrient?.Fat ?? 0;
            calculatedNutritions.Protein += nutrient?.Protein ?? 0;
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