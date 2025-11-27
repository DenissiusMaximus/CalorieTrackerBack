using CalorieTracker.Models;
using Dapper;
using GraphQL;
using System.Data;

namespace CalorieTracker.Repositories
{
    public class MealTypeRepository : IMealTypeRepository
    {
        private readonly IDbConnection _db;

        public MealTypeRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<MealType>> GetAllAsync(int userId)
        {
            string sql = "SELECT * FROM Meal_Type WHERE user_id = @UserId;";

            return await _db.QueryAsync<MealType>(sql, new { UserId = userId });
        }
        
        
        public async Task<IEnumerable<MealType>> GetByIdAsync(IEnumerable<int> ids)
        {
            var sql =
                @"SELECT id, name, user_id as UserId FROM Meal_Type WHERE id IN @ids";

            return await _db.QueryAsync<MealType>(sql, new { ids });
        }

        public async Task<MealType?> GetByIdAsync(int id)
        {
            string sql = "SELECT id, name, user_id as UserId FROM Meal_Type WHERE id = @Id;";

            return await _db.QuerySingleOrDefaultAsync<MealType>(sql, new { Id = id });
        }

        public async Task<MealType> CreateAsync(MealType mealType)
        {
            string sql = @"INSERT INTO Meal_Type (name, user_id)
                           OUTPUT INSERTED.id
                           VALUES (@Name, @UserId);";

            var id = await _db.ExecuteScalarAsync<int>(sql, new { mealType.Name, mealType.UserId });
            mealType.Id = Convert.ToInt32(id);

            return mealType;
        }

        public async Task<MealType> UpdateAsync(MealType mealType)
        {
            string sql = @"UPDATE Meal_Type
                           SET name = @Name
                           WHERE id = @Id AND user_id = @UserId;";

            var affected = await _db.ExecuteAsync(sql, new { mealType.Name, mealType.Id, mealType.UserId });

            if (affected == 0)
            {
                throw new ExecutionError("No meal type found to update");
            }

            return mealType;
        }

        public async Task<MealType> DeleteAsync(int id, int userId)
        {
            string sql = @"DELETE FROM Meal_Type
                           WHERE id = @Id AND user_id = @UserId;";

            MealType? mealType = await GetByIdAsync(id);

            if (mealType == null || mealType.UserId != userId)
            {
                throw new ExecutionError("No meal type found to delete");
            }

            var affected = await _db.ExecuteAsync(sql, new { Id = id, UserId = userId });

            if (affected == 0)
            {
                throw new ExecutionError("No meal type found to delete");
            }

            return mealType;
        }
    }
}
