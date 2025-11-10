using CalorieTracker.Models;
using Dapper;
using System.Data;

namespace CalorieTracker.Repositories
{
    public class FoodEntryRepository : IFoodEntryRepository
    {
        private readonly IDbConnection _db;

        public FoodEntryRepository(IDbConnection db)
        {
            _db = db;
        }


        public async Task<IEnumerable<FoodEntry>?> GetByMealEntryIdAsync(int mealEntryId)
        {
            var sql = @"SELECT id, food_item_id AS FoodItemId, meal_entry_id AS MealEntryId 
                FROM Food_Entry WHERE meal_entry_id = @mealEntryId";

            return await _db.QueryAsync<FoodEntry>(sql, new { mealEntryId });
        }


        public async Task<FoodEntry> CreateAsync(FoodEntry foodEntry)
        {
            var sql = @"
                    INSERT INTO Food_Entry (food_item_id, meal_entry_id, weight_grams)
                    OUTPUT INSERTED.id
                    VALUES (@foodItemId, @mealEntryId, @weightGrams)";

            var id = await _db.ExecuteScalarAsync<int>(sql, new
            {
                foodItemId = foodEntry.FoodItemId,
                mealEntryId = foodEntry.MealEntryId,
                weightGrams = foodEntry.WeightGrams
            });

            foodEntry.Id = Convert.ToInt32(id);


            return foodEntry;
        }
        
        public async Task<bool> DeleteAsync(int foodEntryId)
        {
            var sql = @"DELETE FROM Food_Entry WHERE id = @id";

            if (_db.State != ConnectionState.Open)
            {
                _db.Open();
            }
            
            //TODO перевіряти чи належить юзеру
        
            return await _db.ExecuteAsync(sql, new { id = foodEntryId }) > 0;
        }
    }
}