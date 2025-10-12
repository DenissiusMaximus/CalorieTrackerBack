using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface IRecipeEntryRepository
{
    Task<RecipeEntry?> CreateMealEntry(RecipeEntry recipeEntry);
    Task<RecipeEntry?> GetByMealEntryIdAsync(int mealEntryId);
    Task<IEnumerable<RecipeEntry>> GetByRecipeIdAsync(int recipeId);
}