using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface IRecipeEntryRepository
{
    Task<RecipeEntry?> CreateAsync(RecipeEntry recipeEntry);
    Task<IEnumerable<RecipeEntryDto>> GetByMealEntryIdAsync(IEnumerable<int> mealEntryIds, int userId);
    Task<IEnumerable<RecipeEntry>?> GetByMealEntryIdAsync(int mealEntryId, int userId);
    // Task<IEnumerable<RecipeEntry>> GetByRecipeIdAsync(int recipeId, int userId);
    Task<bool> DeleteAsync(int id, int userId);
}