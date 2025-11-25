using CalorieTracker.Models;

namespace CalorieTracker.Repositories
{
    public interface IFoodItemFullRepository
    {
        public Task<FoodItemFullResult> CreateAsync(FoodItemFull param);
        public Task<IEnumerable<FoodItemFullResult?>?> GetFoodByNameAsync(string name, int userId);
        public Task<IEnumerable<FoodItemFullResult?>?> GetAllAsync(int userId);
        public Task<FoodItemFullResult> DeleteAsync(int userId, int foodItemId);
    }
}
