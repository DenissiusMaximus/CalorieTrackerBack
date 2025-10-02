using CalorieTracker.Models;
using Dapper;
using System.Data;


namespace CalorieTracker.Repositories
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly IDbConnection _db;

        public RecipeRepository(IDbConnection db)
        {
            _db = db;
        }


        public async Task<Recipe> CreateAsync(Recipe recipe)
        {
            string sql = @"INSERT INTO Recipe (name, description, user_id)
                           VALUES (@Name, @Description, @UserId);
                           SELECT LAST_INSERT_ID();";

            var id = await _db.ExecuteScalarAsync(sql, new { recipe.Name, recipe.Description, recipe.UserId }) ?? throw new Exception("Failed to retrieve the inserted recipe id");
            recipe.Id = Convert.ToInt32(id);

            return recipe;
        }

        public async Task<Recipe?> GetByIdAsync(int id)
        {
            string sql = "SELECT * FROM Recipe WHERE id = @Id;";
            return await _db.QuerySingleOrDefaultAsync<Recipe>(sql, new { Id = id });
        }

        public async Task<Recipe> UpdateAsync(Recipe recipe)
        {
            string sql = @"UPDATE Recipe
                           SET name = @Name, description = @Description
                           WHERE id = @Id AND user_id = @UserId;";

            var affected = await _db.ExecuteAsync(sql, new { recipe.Name, recipe.Description, recipe.Id, recipe.UserId });

            if (affected == 0)
            {
                throw new Exception("No recipe found to update");
            }

            return recipe;
        }

        public async Task<Recipe> DeleteAsync(int id, int userId)
        {
            string sql = @"DELETE FROM Recipe
                           WHERE id = @Id AND user_id = @UserId;";

            Recipe? recipe = await GetByIdAsync(id);

            if (recipe == null || recipe.UserId != userId)
            {
                throw new Exception("No recipe found to delete");
            }

            var affected = await _db.ExecuteAsync(sql, new { Id = id, UserId = userId });

            if (affected == 0)
            {
                throw new Exception("No recipe found to delete");
            }

            return recipe;
        }

        public async Task<IEnumerable<Ingredient>> GetIngridientsAsync(int recipeId)
        {
            string sql = "SELECT * FROM Ingredient WHERE recipe_id = @RecipeId;";
            return await _db.QueryAsync<Ingredient>(sql, new { RecipeId = recipeId });
        }

        public async Task<Ingredient?> GetIngridientByIdAsync(int id, int recipeId)
        {
            string sql = "SELECT * FROM Ingredient WHERE id = @Id AND recipe_id = @RecipeId;";
            return await _db.QuerySingleOrDefaultAsync<Ingredient>(sql, new { Id = id, RecipeId = recipeId });
        }

        public async Task<Ingredient> AddIngridientAsync(Ingredient ingredient)
        {
            string sql = @"INSERT INTO Ingredient (recipe_id, food_item_id, weight_grams)
                           VALUES (@RecipeId, @FoodItemId, @WeightGrams);
                           SELECT LAST_INSERT_ID();";

            var id = await _db.ExecuteScalarAsync(sql, new { ingredient.RecipeId, ingredient.FoodItemId, ingredient.WeightGrams }) ?? throw new Exception("Failed to retrieve the inserted ingredient id");
            ingredient.Id = Convert.ToInt32(id);

            return ingredient;
        }

        public async Task<Ingredient> RemoveIngridientAsync(int id, int recipeId)
        {
            string sql = @"DELETE FROM Ingredient
                           WHERE id = @Id AND recipe_id = @RecipeId;";

            Ingredient? ingredient = await GetIngridientByIdAsync(id, recipeId);

            if (ingredient == null)
            {
                throw new Exception("No ingredient found to delete");
            }

            var affected = await _db.ExecuteAsync(sql, new { Id = id, RecipeId = recipeId });

            if (affected == 0)
            {
                throw new Exception("No ingredient found to delete");
            }

            return ingredient;
        }
    }
}
