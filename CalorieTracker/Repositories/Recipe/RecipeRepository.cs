using CalorieTracker.Models;
using Dapper;
using System.Data;


namespace CalorieTracker.Repositories
{
    public class RecipeRepository: IRecipeRepository
    {
        private readonly IDbConnection _db;

        public RecipeRepository(IDbConnection db)
        {
            _db = db;
        }


        public async Task<Recipe> CreateAsync(Recipe recipe)
        {
            string sql = @"INSERT INTO Recipes (Name, Description, UserId)
                           VALUES (@Name, @Description, @UserId);
                           SELECT LAST_INSERT_ID();";

            var id = await _db.ExecuteScalarAsync(sql, new { recipe.Name, recipe.Description, recipe.UserId }) ?? throw new Exception("Failed to retrieve the inserted recipe id");
            recipe.Id = Convert.ToInt32(id);

            return recipe;
        }

        public async Task<Recipe?> GetByIdAsync(int id)
        {
            string sql = "SELECT * FROM Recipes WHERE Id = @Id;";
            return await _db.QuerySingleOrDefaultAsync<Recipe>(sql, new { Id = id });
        }

        public async Task<Recipe> UpdateAsync(Recipe recipe)
        {
            string sql = @"UPDATE Recipes
                           SET Name = @Name, Description = @Description
                           WHERE Id = @Id AND UserId = @UserId;";

            var affected = await _db.ExecuteAsync(sql, new { recipe.Name, recipe.Description, recipe.Id, recipe.UserId });

            if (affected == 0)
            {
                throw new Exception("No recipe found to update");
            }

            return recipe;
        }

        public async Task<Recipe> DeleteAsync(int id, int userId)
        {
            string sql = @"DELETE FROM Recipes
                           WHERE Id = @Id AND UserId = @UserId;";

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
    }
}
