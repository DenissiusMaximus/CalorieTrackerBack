using CalorieTracker.Models;
using Dapper;
using System.Data;

namespace CalorieTracker.Repositories.Nutrition
{
    public class CalorieRepository : INutritionRepository<Calorie>
    {
        private readonly IDbConnection _db;

        public CalorieRepository(IDbConnection db)
        {
            _db = db;
        }


        public async Task CreateAsync(Calorie entity)
        {
            var sql = @"
                INSERT INTO Calorie (calorie_amount, food_item_id)
                VALUES (@calorie_amount, @food_item_id)";

            try
            {
                await _db.ExecuteAsync(sql, new
                {
                    calorie_amount = entity.СalorieAmount,
                    food_item_id = entity.FoodItemId
                });
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to insert calorie into the database", ex);
            }
        }


        public async Task<Calorie?> GetByFoodItemIdAsync(int id)
        {
            var sql = @"SELECT id, calorie_amount AS СalorieAmount, food_item_id AS FoodItemId
                FROM Calorie WHERE food_item_id = @id";

            try
            {
                return await _db.QueryFirstOrDefaultAsync<Calorie>(sql, new { id });
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to get calorie from database", ex);
            }
        }


        public async Task UpdateAsync(Calorie entity)
        {
            var sql = @"UPDATE Calorie
                SET calorie_amount = @calorie_amount
                WHERE id = @id";

            var affected = await _db.ExecuteAsync(sql, new
            {
                calorie_amount = entity.СalorieAmount,
                id = entity.Id
            });

            if (affected == 0)
            {
                throw new Exception($"No calorie found with id {entity.Id}");
            }
        }
    }
}
