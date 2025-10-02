using CalorieTracker.Models;
using Dapper;
using GraphQL;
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
            _db.Open();
            using var t = _db.BeginTransaction();

            string sql = @"INSERT INTO Recipe (name, description, user_id)
                           OUTPUT INSERTED.id, INSERTED.created_at
                           VALUES (@Name, @Description, @UserId);";

            var res = await _db.QuerySingleAsync<(int Id, DateTime CreatedAt)>(sql, new { recipe.Name, recipe.Description, recipe.UserId }, t);
            recipe.Id = res.Id;
            recipe.CreatedAt = res.CreatedAt;

            if (recipe.Ingredients != null && recipe.Ingredients.Any())
            {
                foreach (var ingridient in recipe.Ingredients)
                {
                    ingridient.RecipeId = recipe.Id;
                }

                string iSql = @"INSERT INTO Ingredient (recipe_id, food_item_id, weight_grams)
                                VALUES (@RecipeId, @FoodItemId, @WeightGrams);";

                await _db.ExecuteAsync(iSql, recipe.Ingredients, t);
            }

            t.Commit();

            return recipe;
        }

        public async Task<IEnumerable<Recipe>> GetAllAsync(int userId)
        {
            string sql = @"SELECT 
                            r.id, r.name, r.description, r.user_id as UserId, r.created_at as CreatedAt, 
                            i.id, i.recipe_id as RecipeId, i.food_item_id as FoodItemId, i.weight_grams as WeightGrams, 
                            f.id, f.name, f.user_id as UserId
                            FROM Recipe r
                            LEFT JOIN Ingredient i ON r.id = i.recipe_id
                            LEFT JOIN Food_Item f ON i.food_item_id = f.id
                            WHERE r.user_id = @UserId;";

            var recipeDict = new Dictionary<int, Recipe>();

            await _db.QueryAsync<Recipe, Ingredient, FoodItem, Recipe>(sql, (recipe, ingredient, foodItem) =>
            {
                if (!recipeDict.TryGetValue(recipe.Id, out var currentRecipe))
                {
                    currentRecipe = recipe;
                    recipeDict.Add(currentRecipe.Id, currentRecipe);
                }

                if (ingredient != null)
                {
                    ingredient.FoodItem = foodItem;
                    currentRecipe.Ingredients.Add(ingredient);
                }

                return currentRecipe;
            }, new { UserId = userId }, splitOn: "id,id");

            return recipeDict.Values;
        }

        public async Task<Recipe?> GetByIdAsync(int id)
        {
            string sql = @"SELECT 
                            r.id, r.name, r.description, r.user_id as UserId, r.created_at as CreatedAt,
                            i.id, i.recipe_id as RecipeId, i.food_item_id as FoodItemId, i.weight_grams as WeightGrams,
                            f.id, f.name, f.user_id as UserId
                            FROM Recipe r
                            LEFT JOIN Ingredient i ON r.id = i.recipe_id
                            LEFT JOIN Food_Item f ON i.food_item_id = f.id
                            WHERE r.id = @Id;";
            
            var recipeDict = new Dictionary<int, Recipe>();

            await _db.QueryAsync<Recipe, Ingredient, FoodItem, Recipe>(sql, (recipe, ingredient, foodItem) =>
            {
                if (!recipeDict.TryGetValue(recipe.Id, out var currentRecipe))
                {
                    currentRecipe = recipe;
                    recipeDict.Add(currentRecipe.Id, currentRecipe);
                }

                if (ingredient != null)
                {
                    ingredient.FoodItem = foodItem;
                    currentRecipe.Ingredients.Add(ingredient);
                }

                return currentRecipe;
            }, new { Id = id }, splitOn: "id,id");

            return recipeDict.Values.FirstOrDefault();
        }

        public async Task<Recipe> UpdateAsync(Recipe recipe)
        {
            string sql = @"UPDATE Recipe
                           SET name = @Name, description = @Description
                           WHERE id = @Id AND user_id = @UserId;";

            var affected = await _db.ExecuteAsync(sql, new { recipe.Name, recipe.Description, recipe.Id, recipe.UserId });

            if (affected == 0)
            {
                throw new ExecutionError("No recipe found to update");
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
                throw new ExecutionError("No recipe found to delete");
            }

            var affected = await _db.ExecuteAsync(sql, new { Id = id, UserId = userId });

            if (affected == 0)
            {
                throw new ExecutionError("No recipe found to delete");
            }

            return recipe;
        }

        public async Task<IEnumerable<Ingredient>> GetIngridientsAsync(int recipeId)
        {
            string sql = "SELECT id, recipe_id as recipeId, food_item_id as foodItemId, weight_grams as weightGrams FROM Ingredient WHERE recipe_id = @RecipeId;";
            return await _db.QueryAsync<Ingredient>(sql, new { RecipeId = recipeId });
        }

        public async Task<Ingredient?> GetIngridientByIdAsync(int id, int recipeId)
        {
            string sql = "SELECT id, recipe_id as recipeId, food_item_id as foodItemId, weight_grams as weightGrams FROM Ingredient WHERE id = @Id AND recipe_id = @RecipeId;";
            return await _db.QuerySingleOrDefaultAsync<Ingredient>(sql, new { Id = id, RecipeId = recipeId });
        }

        public async Task<Ingredient> AddIngridientAsync(Ingredient ingredient)
        {
            string sql = @"INSERT INTO Ingredient (recipe_id, food_item_id, weight_grams)
                           OUTPUT INSERTED.id
                           VALUES (@RecipeId, @FoodItemId, @WeightGrams);";

            var id = await _db.ExecuteScalarAsync<int>(sql, new { ingredient.RecipeId, ingredient.FoodItemId, ingredient.WeightGrams });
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
                throw new ExecutionError("No ingredient found to delete");
            }

            var affected = await _db.ExecuteAsync(sql, new { Id = id, RecipeId = recipeId });

            if (affected == 0)
            {
                throw new ExecutionError("No ingredient found to delete");
            }

            return ingredient;
        }
    }
}
