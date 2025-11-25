using CalorieTracker.Models;

namespace CalorieTracker.Repositories
{
    public interface IMealTypeRepository
    {
        public Task<IEnumerable<MealType>> GetAllAsync(int userId);

        public Task<MealType?> GetByIdAsync(int id);

        Task<IEnumerable<MealType>> GetByIdAsync(IEnumerable<int> ids);

        public Task<MealType> CreateAsync(MealType mealType);

        public Task<MealType> UpdateAsync(MealType mealType);

        public Task<MealType> DeleteAsync(int id, int userId);
    }
}
