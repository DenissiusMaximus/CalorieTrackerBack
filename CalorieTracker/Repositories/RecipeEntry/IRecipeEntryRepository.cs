using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface IRecipeEntryRepository
{
    Task<RecipeEntry?> CreateAsync(RecipeEntry recipeEntry);
    Task<IEnumerable<RecipeEntry>?> GetByMealEntryIdAsync(int mealEntryId);
    Task<IEnumerable<RecipeEntry>> GetByRecipeIdAsync(int recipeId);
    Task<bool> DeleteAsync(int id);
}