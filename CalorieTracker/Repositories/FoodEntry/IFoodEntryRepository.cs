using CalorieTracker.Models;

namespace CalorieTracker.Repositories
{
    public interface IFoodEntryRepository
    {
        public Task<FoodEntry> CreateAsync(FoodEntry foodEntry);
        public Task<FoodEntry?> GetByMealEntryIdAsync(int mealEntryId);
    }
}
