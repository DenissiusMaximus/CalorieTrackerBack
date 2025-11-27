using CalorieTracker.Data;
using CalorieTracker.Models;
using Dapper;
using System.Data;

namespace CalorieTracker.Repositories.Nutrition
{
    public class NutrientRepository : INutritionRepository<Nutrient>
    {
        private readonly IDbConnection _db;
        private readonly IDbConnectionFactory _dbFactory;

        public NutrientRepository(IDbConnection db, IDbConnectionFactory dbFactory)
        {
            _db = db;
            _dbFactory = dbFactory;
        }

        public async Task<Nutrient> CreateAsync(Nutrient nutrient)
        {
            var sql = @"INSERT INTO Nutrient (fat, protein, carbohydrates, food_item_id)
                OUTPUT INSERTED.id VALUES (@fat, @protein, @carbohydrates, @food_item_id)";

            var id = await _db.ExecuteScalarAsync<int>(sql, new
            {
                fat = nutrient.Fat,
                protein = nutrient.Protein,
                carbohydrates = nutrient.Carbohydrates,
                food_item_id = nutrient.FoodItemId
            });

            nutrient.Id = id;

            return nutrient;
        }

        public async Task<Nutrient?> GetByFoodItemIdAsync(int id)
        {
            using var db = _dbFactory.CreateConnection();

            var sql = @"SELECT id, fat, protein, carbohydrates, food_item_id AS FoodItemId 
                FROM Nutrient WHERE food_item_id = @id";

            return await db.QueryFirstOrDefaultAsync<Nutrient>(sql, new { id });
        }

        public async Task<IDictionary<int, Nutrient>> GetByFoodItemIdsAsync(IEnumerable<int> foodItemIds, CancellationToken ct)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = @"SELECT id, fat, protein, carbohydrates, food_item_id AS FoodItemId 
                FROM Nutrient WHERE food_item_id IN @foodItemIds";

            var nutrients = await db.QueryAsync<Nutrient>(new CommandDefinition(
                sql,
                new { foodItemIds },
                cancellationToken: ct
            ));

            return nutrients.ToDictionary(n => n.FoodItemId);
        }

        public async Task<Nutrient> UpdateAsync(Nutrient nutrient)
        {
            var sql = @"UPDATE Nutrient
                SET fat = @fat,
                protein = @protein,
                carbohydrates = @carbohydrates
                WHERE id = @id";

            var affected = await _db.ExecuteAsync(sql, new
            {
                fat = nutrient.Fat,
                protein = nutrient.Protein,
                carbohydrates = nutrient.Carbohydrates,
                id = nutrient.Id
            });

            if (affected == 0)
            {
                throw new Exception($"No nutrient found with id {nutrient.Id}");
            }

            return nutrient;
        }

        public async Task<Nutrient?> GetByIdAsync(int nutritionId)
        {
            var sql = @"SELECT id, fat, protein, carbohydrates, food_item_id AS FoodItemId 
                FROM Nutrient WHERE id = @id";

            return await _db.QueryFirstOrDefaultAsync<Nutrient>(sql, new { id = nutritionId });
        }

        public async Task<Nutrient?> DeleteAsync(int nutritionId)
        {
            Nutrient? nutrient = await GetByIdAsync(nutritionId);

            if (nutrient == null)
            {
                throw new Exception("No nutrient found to delete");
            }

            string sql = @"DELETE FROM Nutrient WHERE id = @id";

            int affected = await _db.ExecuteAsync(sql, new { id = nutritionId });

            if (affected == 0)
            {
                return null;
            }

            return nutrient;
        }
    }
}
