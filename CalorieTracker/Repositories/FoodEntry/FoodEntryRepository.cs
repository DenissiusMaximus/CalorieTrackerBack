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


        public async Task<FoodEntry?> GetByMealEntryIdAsync(int mealEntryId)
        {
            var sql = @"SELECT id, food_item_id AS FoodItemId, meal_entry_id AS MealEntryId 
                FROM Food_Entry WHERE meal_entry_id = @mealEntryId";

            return await _db.QuerySingleOrDefaultAsync<FoodEntry>(sql, new { mealEntryId });
        }


        public async Task<FoodEntry> CreateAsync(FoodEntry foodEntry)
        {
            var sql = @"INSERT INTO Food_Entry
                VALUES (@foodItemId, @mealEntryId)";

            var id = await _db.ExecuteAsync(sql, new
            {
                foodItemId = foodEntry.FoodItemId,
                mealEntryId = foodEntry.MealEntryId
            });

            foodEntry.Id = Convert.ToInt32(id);

            return foodEntry;
        }
    }
}
