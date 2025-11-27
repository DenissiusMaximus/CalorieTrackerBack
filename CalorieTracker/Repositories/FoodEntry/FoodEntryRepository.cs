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


        public async Task<IEnumerable<FoodEntry>?> GetByMealEntryIdAsync(int mealEntryId, int userId)
        {
            var sql = @"SELECT id, food_item_id AS FoodItemId, meal_entry_id AS MealEntryId, user_id AS UserId, weight_grams AS WeightGrams
                FROM Food_Entry WHERE meal_entry_id = @mealEntryId AND user_id = @userId";

            return await _db.QueryAsync<FoodEntry>(sql, new { mealEntryId, userId });
        }


        public async Task<IEnumerable<FoodEntry>?> GetByFoodItemIdAsync(int foodItemId, int userId)
        {
            var sql = @"SELECT id, food_item_id AS FoodItemId, meal_entry_id AS MealEntryId, user_id AS UserId, weight_grams AS WeightGrams
                FROM Food_Entry WHERE food_item_id = @foodItemId AND user_id = @userId";
            return await _db.QueryAsync<FoodEntry>(sql, new { foodItemId, userId });
        }

        public async Task<FoodEntry> CreateAsync(FoodEntry foodEntry)
        {
            var sql = @"
                    INSERT INTO Food_Entry (food_item_id, meal_entry_id, weight_grams, user_id )
                    OUTPUT INSERTED.id
                    VALUES (@foodItemId, @mealEntryId, @weightGrams, @userId)";

            var id = await _db.ExecuteScalarAsync<int>(sql, new
            {
                userId = foodEntry.UserId,
                foodItemId = foodEntry.FoodItemId,
                mealEntryId = foodEntry.MealEntryId,
                weightGrams = foodEntry.WeightGrams
            });

            foodEntry.Id = Convert.ToInt32(id);


            return foodEntry;
        }
        
        public async Task<bool> DeleteAsync(int foodEntryId, int userId)
        {
            var sql = @"DELETE FROM Food_Entry WHERE id = @id AND user_id = @userId";

            if (_db.State != ConnectionState.Open)
            {
                _db.Open();
            }
            
            //TODO перевіряти чи належить юзеру
        
            return await _db.ExecuteAsync(sql, new { id = foodEntryId, userId }) > 0;
        }
    }
}