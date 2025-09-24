using CalorieTracker.Models;


namespace CalorieTracker.Repositories
{
    public interface IRecipeRepository
    {
        public Task<Recipe> CreateAsync(Recipe recipe);

        public Task<Recipe?> GetByIdAsync(int id);

        public Task<Recipe> UpdateAsync(Recipe recipe);

        public Task<Recipe> DeleteAsync(int id, int userId);
    }
}
