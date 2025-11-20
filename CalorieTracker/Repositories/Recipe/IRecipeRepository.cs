using CalorieTracker.Models;


namespace CalorieTracker.Repositories
{
    public interface IRecipeRepository
    {
        Task<IEnumerable<Recipe>> GetAllAsync(int userId, string? search = null);
        public Task<Recipe> CreateAsync(Recipe recipe);

        public Task<Recipe?> GetByIdAsync(int id);

        public Task<Recipe> UpdateAsync(Recipe recipe);

        public Task<Recipe> DeleteAsync(int id, int userId);

        public Task<IEnumerable<Ingredient>> GetIngredientsAsync(int recipeId);

        public Task<ILookup<int, Ingredient>> GetIngredientsByRecipeIdsAsync(IEnumerable<int> recipeIds, CancellationToken ct);

        public Task<Ingredient?> GetIngridientByIdAsync(int id, int recipeId);

        public Task<Ingredient> AddIngridientAsync(Ingredient ingredient);

        public Task<Ingredient> RemoveIngridientAsync(int id, int recipeId);
    }
}
