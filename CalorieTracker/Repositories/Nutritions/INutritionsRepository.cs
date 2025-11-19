using CalorieTracker.Models;

namespace CalorieTracker.Repositories
{
    public interface INutritionsRepository
    {
        public Task<Nutritions?> GetByFoodItemIdAsync(int foodItemId);
    }
}
