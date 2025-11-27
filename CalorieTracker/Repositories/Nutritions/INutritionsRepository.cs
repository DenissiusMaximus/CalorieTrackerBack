using CalorieTracker.Models;

namespace CalorieTracker.Repositories
{
    public interface INutritionsRepository
    {
        public Task<Nutritions?> GetByFoodItemIdAsync(int foodItemId);
        public Task<IDictionary<int, Nutritions>> GetByFoodItemIdsAsync(IEnumerable<int> foodItemIds, CancellationToken ct);
    }
}
