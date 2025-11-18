using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface IMealEntryFullRepository
{
    Task<List<MealEntryFull>?> GetByUserIdAsync(int userId);
    Task<MealEntryFull?> GetByIdAsync(int id, int userId);
    Task<List<MealEntryFull>?> GetByDateAsync(int userId, DateTime date);

    Task<bool> CreateAsync<T>(DateTime? consumedAt, int userId, T mealEntryItem, int? mealTypeId,
        decimal weightGrams) where T : IMealEntryItem;
    
    Task<bool> DeleteAsync(int mealEntryId, int userId);
    Task<List<MealEntryFull>?> GetLastMealEntries(int userId, int limit = 5);
}