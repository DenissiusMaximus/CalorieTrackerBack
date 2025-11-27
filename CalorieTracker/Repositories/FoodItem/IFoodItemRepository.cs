using CalorieTracker.Models;

namespace CalorieTracker.Repositories
{
    public interface IFoodItemRepository
    {
        public Task<FoodItem> CreateAsync(string name, int userId, int? externalId);
        public Task<FoodItem> UpdateAsync(FoodItem foodItem);
        public Task<FoodItem> DeleteAsync(int id, int userId);
        public Task<FoodItem?> GetByIdAsync(int id);
        public Task<IDictionary<int, FoodItem>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct);
        public Task<IEnumerable<FoodItem?>> GetByNameAsync(string name, int userId);
        public Task<IEnumerable<FoodItem>> GetAllAsync(int userId);
    }
}
