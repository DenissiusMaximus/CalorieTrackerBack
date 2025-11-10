using CalorieTracker.Models;

namespace CalorieTracker.Repositories
{
    public interface IFoodEntryRepository
    {
        public Task<FoodEntry> CreateAsync(FoodEntry foodEntry);
        public Task<IEnumerable<FoodEntry>?> GetByMealEntryIdAsync(int mealEntryId);
        Task<bool> DeleteAsync(int recipeEntryId);
    }
}
