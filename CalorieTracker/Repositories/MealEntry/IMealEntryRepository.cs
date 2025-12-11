using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface IMealEntryRepository
{
    Task<MealEntry?> GetByIdAsync(int id);
    Task<IEnumerable<MealEntry?>> GetByIdAsync(IEnumerable<int> ids);
    Task<IEnumerable<MealEntry>> GetByUserIdAsync(int userId);
    Task<IEnumerable<MealEntry?>> GetByDateRange(int userId, DateTime from, DateTime to);
    Task<IEnumerable<MealEntry>> GetByConsumedAtAsync(int userId, DateTime consumedAt);
    Task<IEnumerable<MealEntry>> GetByConsumedAtAsync(int userId, DateTime consumedAt, int? mealTypeId);
    Task<bool> DeleteAsync(int id);
    Task<MealEntry?> CreateAsync(MealEntry mealEntry);
    Task<MealEntry> UpdateAsync(MealEntry mealEntry);
}
