using CalorieTracker.Models;
using Dapper;
using System.Data;

namespace CalorieTracker.Repositories.Nutrition
{
    public class NutrientRepository : INutritionRepository<Nutrient>
    {
        private readonly IDbConnection _db;

        public NutrientRepository(IDbConnection db)
        {
            _db = db;
        }


        public async Task<Nutrient> CreateAsync(Nutrient nutrient)
        {
            var sql = @"INSERT INTO Nutrient (fat, protein, carbohydrates, food_item_id)
                VALUES (@fat, @protein, @carbohydrates, @food_item_id)";

            try
            {
                var id = await _db.ExecuteAsync(sql, new
                {
                    fat = nutrient.Fat,
                    protein = nutrient.Protein,
                    carbohydrates = nutrient.Carbohydrates,
                    food_item_id = nutrient.FoodItemId
                });

                nutrient.Id = Convert.ToInt32(id);

                return nutrient;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to insert nutrient into the database", ex);
            }
        }


        public async Task<Nutrient?> GetByFoodItemIdAsync(int id)
        {
            var sql = @"SELECT id, fat, protein, carbohydrates, food_item_id AS FoodItemId 
                FROM Nutrient WHERE food_item_id = @id";

            try
            {
                return await _db.QueryFirstOrDefaultAsync<Nutrient>(sql, new { id });
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to get nutrient from database", ex);
            }
        }


        public async Task<Nutrient> UpdateAsync(Nutrient nutrient)
        {
            var sql = @"UPDATE Nutrient
                SET fat = @fat,
                protein = @protein,
                carbohydrates = @carbohydrates
                WHERE id = @id";

            try
            {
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
            catch (Exception ex)
            {
                throw new Exception("Failed to update nutrient", ex);
            }
        }
    }
}
