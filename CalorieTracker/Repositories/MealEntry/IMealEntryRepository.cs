using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface IMealEntryRepository
{
    Task<MealEntry> GetById(int id);
    Task<IEnumerable<MealEntry>> GetByUserId(int id);
    Task<IEnumerable<MealEntry>> GetByConsumedAt(DateTime consumedAt);
    Task<MealEntry> Create(Models.MealEntry mealEntry);
}