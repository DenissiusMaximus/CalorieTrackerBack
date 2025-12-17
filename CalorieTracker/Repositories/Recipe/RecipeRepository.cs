using CalorieTracker.Models;
using Dapper;
using System.Data;
using GraphQL;
using CalorieTracker.Data;

namespace CalorieTracker.Repositories
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public RecipeRepository(IDbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }


        public async Task<Recipe> CreateAsync(Recipe recipe)
        {
            using var db = _dbFactory.CreateConnection();
            using var t = db.BeginTransaction();

            string sql = @"INSERT INTO Recipe (name, description, user_id)
                           OUTPUT INSERTED.id, INSERTED.created_at
                           VALUES (@Name, @Description, @UserId);";

            var res = await db.QuerySingleAsync<(int Id, DateTime CreatedAt)>(sql, new { recipe.Name, recipe.Description, recipe.UserId }, t);
            recipe.Id = res.Id;
            recipe.CreatedAt = res.CreatedAt;

            if (recipe.Ingredients != null && recipe.Ingredients.Any())
            {
                foreach (var ingridient in recipe.Ingredients)
                {
                    ingridient.RecipeId = recipe.Id;
                    ingridient.FoodItemId = ingridient.FoodItem.Id;
                }

                string iSql = @"INSERT INTO Ingredient (recipe_id, food_item_id, weight_grams)
                                VALUES (@RecipeId, @FoodItemId, @WeightGrams);";

                await db.ExecuteAsync(iSql, recipe.Ingredients, t);
            }

            t.Commit();

            return recipe;
        }

        public async Task<IEnumerable<Recipe>> GetAllAsync(int userId, string? search = null)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = @"SELECT 
                            r.id,
                            r.name,
                            r.description,
                            r.user_id AS UserId,
                            r.created_at AS CreatedAt
                            FROM Recipe r
                            WHERE r.user_id = @UserId";
            
            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += " AND r.name LIKE '%' + @Search + '%'";
            }

            return await db.QueryAsync<Recipe>(sql, new { UserId = userId, Search = search });
        }

        public async Task<Recipe?> GetByIdAsync(int id)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = @"SELECT 
                            r.id,
                            r.name,
                            r.description,
                            r.user_id AS UserId,
                            r.created_at AS CreatedAt
                            FROM Recipe r
                            WHERE r.id = @Id;";

            return await db.QuerySingleOrDefaultAsync<Recipe>(sql, new { Id = id });
        }

        public async Task<Recipe> UpdateAsync(Recipe recipe)
        {
            using var db = _dbFactory.CreateConnection();
            using var t = db.BeginTransaction();

            string updateRecipeSql = @"UPDATE Recipe
                           SET name = @Name, description = @Description
                           WHERE id = @Id AND user_id = @UserId;";

            var affected = await db.ExecuteAsync(updateRecipeSql, new { recipe.Name, recipe.Description, recipe.Id, recipe.UserId }, t);

            if (affected == 0)
            {
                throw new ExecutionError("No recipe found to update");
            }

            string deleteIngredientsSql = @"DELETE FROM Ingredient
                                            WHERE recipe_id = @RecipeId;";

            await db.ExecuteAsync(deleteIngredientsSql, new { RecipeId = recipe.Id }, t);

            if (recipe.Ingredients != null && recipe.Ingredients.Any())
            {
                foreach (var ingredient in recipe.Ingredients)
                {
                    ingredient.RecipeId = recipe.Id;
                }

                string insertIngredientSql = @"INSERT INTO Ingredient (recipe_id, food_item_id, weight_grams)
                                                     VALUES (@RecipeId, @FoodItemId, @WeightGrams);";

                await db.ExecuteAsync(
                    insertIngredientSql,
                    recipe.Ingredients,
                    t
                );
            }

            t.Commit();

            return recipe;
        }

        public async Task<Recipe> DeleteAsync(int id, int userId)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = @"DELETE FROM Recipe
                           WHERE id = @Id AND user_id = @UserId;";

            Recipe? recipe = await GetByIdAsync(id);

            if (recipe == null || recipe.UserId != userId)
            {
                throw new ExecutionError("No recipe found to delete");
            }

            var affected = await db.ExecuteAsync(sql, new { Id = id, UserId = userId });

            if (affected == 0)
            {
                throw new ExecutionError("No recipe found to delete");
            }

            return recipe;
        }

        public async Task<IEnumerable<Ingredient>> GetIngredientsAsync(int recipeId)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = @"SELECT 
                            id,
                            recipe_id AS RecipeId,
                            food_item_id AS FoodItemId,
                            weight_grams AS WeightGrams
                            FROM Ingredient
                            WHERE recipe_id = @RecipeId;";

            return await db.QueryAsync<Ingredient>(sql, new { RecipeId = recipeId });
        }

        public async Task<Ingredient?> GetIngridientByIdAsync(int id, int recipeId)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = "SELECT id, recipe_id as recipeId, food_item_id as foodItemId, weight_grams as weightGrams FROM Ingredient WHERE id = @Id AND recipe_id = @RecipeId;";

            return await db.QuerySingleOrDefaultAsync<Ingredient>(sql, new { Id = id, RecipeId = recipeId });
        }

        public async Task<Ingredient> AddIngridientAsync(Ingredient ingredient)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = @"INSERT INTO Ingredient (recipe_id, food_item_id, weight_grams)
                           OUTPUT INSERTED.id
                           VALUES (@RecipeId, @FoodItemId, @WeightGrams);";

            var id = await db.ExecuteScalarAsync<int>(sql, new { ingredient.RecipeId, ingredient.FoodItemId, ingredient.WeightGrams });
            ingredient.Id = Convert.ToInt32(id);

            return ingredient;
        }

        public async Task<Ingredient> RemoveIngridientAsync(int id, int recipeId)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = @"DELETE FROM Ingredient
                           WHERE id = @Id AND recipe_id = @RecipeId;";

            Ingredient? ingredient = await GetIngridientByIdAsync(id, recipeId);

            if (ingredient == null)
            {
                throw new ExecutionError("No ingredient found to delete");
            }

            var affected = await db.ExecuteAsync(sql, new { Id = id, RecipeId = recipeId });

            if (affected == 0)
            {
                throw new ExecutionError("No ingredient found to delete");
            }

            return ingredient;
        }

        public async Task<ILookup<int, Ingredient>> GetIngredientsByRecipeIdsAsync(IEnumerable<int> recipeIds, CancellationToken ct)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = @"SELECT id, recipe_id AS RecipeId, food_item_id AS FoodItemId, weight_grams AS WeightGrams
                            FROM Ingredient
                            WHERE recipe_id IN @recipeIds";

            var ingredients = await db.QueryAsync<Ingredient>(new CommandDefinition(
                sql,
                new { recipeIds },
                cancellationToken: ct
            ));

            return ingredients.ToLookup(i => i.RecipeId);
        }
    }
}
