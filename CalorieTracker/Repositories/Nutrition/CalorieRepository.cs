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


        public async Task<Calorie> CreateAsync(Calorie calorie)
        {
            var sql = @"INSERT INTO Calorie (calorie_amount, food_item_id)
                VALUES (@calorie_amount, @food_item_id)";

            try
            {
                var id = await _db.ExecuteAsync(sql, new
                {
                    calorie_amount = calorie.СalorieAmount,
                    food_item_id = calorie.FoodItemId
                });

                calorie.Id = Convert.ToInt32(id);

                return calorie;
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


        public async Task<Calorie> UpdateAsync(Calorie calorie)
        {
            var sql = @"UPDATE Calorie
                SET calorie_amount = @calorie_amount
                WHERE id = @id";

            try
            {
                var affected = await _db.ExecuteAsync(sql, new
                {
                    calorie_amount = calorie.СalorieAmount,
                    id = calorie.Id
                });

                if (affected == 0)
                {
                    throw new Exception($"No calorie found with id {calorie.Id}");
                }

                return calorie;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update calorie", ex);
            }
        }
    }
}
