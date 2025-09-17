using CalorieTracker.Models;

namespace CalorieTracker.Repositories.Nutrition
{
    public interface INutritionRepository<T>
    {
        public Task CreateAsync(T entity);

        public Task UpdateAsync(T entity);
        public Task<T?> GetByFoodItemIdAsync(int id);
    }
}
