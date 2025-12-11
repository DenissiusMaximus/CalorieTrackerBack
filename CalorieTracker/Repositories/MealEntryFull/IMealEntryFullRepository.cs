using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public enum MealEntryItemType
{
    FoodItem,
    Recipe
}

public interface IMealEntryFullRepository
{
    Task<List<MealEntryFull>?> GetByUserIdAsync(int userId);
    Task<List<MealEntryFull>?> GetByIdAsync(IEnumerable<int> ids, int userId);
    Task<List<MealEntryFull>?> GetByDateAsync(int userId, DateTime date);
    
    Task<bool> CreateAsync(DateTime? consumedAt, int userId, int fatSecretId, int? mealTypeId,
        decimal weightGrams, MealEntryItemType type);

    Task<bool> CreateAsync(DateTime? consumedAt, int userId, FoodItem mealEntryItem, int? mealTypeId,
        decimal weightGrams);

    Task<bool> CreateAsync(DateTime? consumedAt, int userId, Recipe mealEntryItem, int? mealTypeId,
        decimal weightGrams);
    
    Task<bool> DeleteAsync(int mealEntryId, int userId);

    Task<List<MealEntryFull>?> GetLastMealEntries(int userId, int limit = 5);
}