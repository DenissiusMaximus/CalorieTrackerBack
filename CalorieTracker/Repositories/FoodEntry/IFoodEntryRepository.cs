using CalorieTracker.Models;

namespace CalorieTracker.Repositories
{
    public interface IFoodEntryRepository
    {
        public Task<FoodEntry?> CreateAsync(FoodEntry foodEntry);
        Task<IEnumerable<FoodEntryDto>> GetByMealEntryIdAsync(IEnumerable<int> mealEntryIds, int userId);
        public Task<IEnumerable<FoodEntry>?> GetByMealEntryIdAsync(int mealEntryId, int userId);
        public Task<IEnumerable<FoodEntry>?> GetByFoodItemIdAsync(int foodItemId, int userId);
        Task<bool> DeleteAsync(int recipeEntryId, int userId);
    }
}
