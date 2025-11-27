using CalorieTracker.Data;
using CalorieTracker.Models;
using Dapper;
using System.Data;

namespace CalorieTracker.Repositories.Nutrition
{
    public class CalorieRepository : INutritionRepository<Calorie>
    {
        private readonly IDbConnection _db;
        private readonly IDbConnectionFactory _dbFactory;

        public CalorieRepository(IDbConnection db, IDbConnectionFactory dbFactory)
        {
            _db = db;
            _dbFactory = dbFactory;
        }

        public async Task<Calorie> CreateAsync(Calorie calorie)
        {
            var sql = @"INSERT INTO Calorie (calorie_amount, food_item_id)
                VALUES (@calorie_amount, @food_item_id)";

            var id = await _db.ExecuteAsync(sql, new
            {
                calorie_amount = calorie.CalorieAmount,
                food_item_id = calorie.FoodItemId
            });

            calorie.Id = Convert.ToInt32(id);

            return calorie;
        }

        public async Task<Calorie?> GetByFoodItemIdAsync(int id)
        {
            using var db = _dbFactory.CreateConnection();

            var sql = @"SELECT id, calorie_amount AS CalorieAmount, food_item_id AS FoodItemId
                FROM Calorie WHERE food_item_id = @id";

            return await db.QueryFirstOrDefaultAsync<Calorie>(sql, new { id });
        }

        public async Task<IDictionary<int, Calorie>> GetByFoodItemIdsAsync(IEnumerable<int> foodItemIds, CancellationToken ct)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = @"SELECT id, calorie_amount AS CalorieAmount, food_item_id AS FoodItemId
                FROM Calorie WHERE food_item_id IN @foodItemIds";

            var calories = await db.QueryAsync<Calorie>(new CommandDefinition(
                sql,
                new { foodItemIds },
                cancellationToken: ct
            ));

            return calories.ToDictionary(c => c.FoodItemId);
        }
        public async Task<Calorie?> GetByIdAsync(int nutritionId)
        {
            var sql = @"SELECT id, calorie_amount AS CalorieAmount, food_item_id AS FoodItemId
                FROM Calorie WHERE id = @id";

            return await _db.QueryFirstOrDefaultAsync<Calorie>(sql, new { id = nutritionId });
        }

        public async Task<Calorie> UpdateAsync(Calorie calorie)
        {
            var sql = @"UPDATE Calorie
                SET calorie_amount = @calorie_amount
                WHERE id = @id";

            var affected = await _db.ExecuteAsync(sql, new
            {
                calorie_amount = calorie.CalorieAmount,
                id = calorie.Id
            });

            if (affected == 0)
            {
                throw new Exception($"No calorie found with id {calorie.Id}");
            }

            return calorie;
        }

        public async Task<Calorie?> DeleteAsync(int nutritionId)
        {
            Calorie? calorie = await GetByIdAsync(nutritionId);

            if (calorie == null)
            {
                throw new Exception("No calorie found to delete");
            }

            string sql = @"DELETE FROM Calorie WHERE id = @id";

            int affected = await _db.ExecuteAsync(sql, new { id = nutritionId });

            if (affected == 0)
            {
                return null;
            }

            return calorie;
        }
    }
}
