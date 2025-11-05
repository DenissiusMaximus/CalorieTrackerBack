using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface IMealEntryFullRepository
{
    Task<List<MealEntryFull>?> GetFullMealEntriesByUserIdAsync(int userId);
    Task<MealEntryFull?> GetFullMealEntryAsync(int id);
    Task<List<MealEntryFull>?> GetFullMealEntriesByDateAsync(int userId, DateTime date);

    Task<List<MealEntryFull>?> CreateAsync<T>(DateTime? consumedAt, int userId, T mealEntryItem, int mealTypeId,
        decimal weightGrams) where T : IMealEntryItem;
}