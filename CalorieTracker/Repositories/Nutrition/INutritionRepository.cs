using CalorieTracker.Models;

namespace CalorieTracker.Repositories.Nutrition
{
    public interface INutritionRepository<T>
    {
        public Task<T> CreateAsync(T entity);

        public Task<T> UpdateAsync(T entity);
        public Task<T?> GetByFoodItemIdAsync(int id);
    }
}
