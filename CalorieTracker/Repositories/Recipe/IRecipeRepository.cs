using CalorieTracker.Models;


namespace CalorieTracker.Repositories
{
    public interface IRecipeRepository
    {
        public Task<IEnumerable<Recipe>> GetAllAsync(int userId);
        public Task<Recipe> CreateAsync(Recipe recipe);

        public Task<Recipe?> GetByIdAsync(int id);

        public Task<Recipe> UpdateAsync(Recipe recipe);

        public Task<Recipe> DeleteAsync(int id, int userId);

        public Task<IEnumerable<Ingredient>> GetIngridientsAsync(int recipeId);

        public Task<Ingredient?> GetIngridientByIdAsync(int id, int recipeId);

        public Task<Ingredient> AddIngridientAsync(Ingredient ingredient);

        public Task<Ingredient> RemoveIngridientAsync(int id, int recipeId);
    }
}
