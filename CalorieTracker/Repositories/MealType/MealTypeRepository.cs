using CalorieTracker.Models;
using Dapper;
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
            string sql = "SELECT * FROM MealTypes WHERE UserId = @UserId;";

            try
            {
                var mealTypes = await _db.QueryAsync<MealType>(sql, new { UserId = userId });

                return mealTypes;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve meal types", ex);
            }
        }

        public async Task<MealType?> GetByIdAsync(int id)
        {
            string sql = "SELECT * FROM MealTypes WHERE Id = @Id;";
            try
            {
                var mealType = await _db.QuerySingleOrDefaultAsync<MealType>(sql, new { Id = id });
                return mealType;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve meal type", ex);
            }
        }

        public async Task<MealType> CreateAsync(MealType mealType)
        {
            string sql = @"INSERT INTO MealTypes (Name, UserId)
                           VALUES (@Name, @UserId);
                           SELECT LAST_INSERT_ID();";

            try
            {
                var id = await _db.ExecuteScalarAsync(sql, new { mealType.Name, mealType.UserId }) ?? throw new Exception("Failed to retrieve the inserted meal type id");

                mealType.Id = Convert.ToInt32(id);

                return mealType;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create meal type", ex);
            }
        }

        public async Task<MealType> UpdateAsync(MealType mealType)
        {
            string sql = @"UPDATE MealTypes
                           SET Name = @Name
                           WHERE Id = @Id AND UserId = @UserId;";

            try
            {
                var affected = await _db.ExecuteAsync(sql, new { mealType.Name, mealType.Id, mealType.UserId });

                if (affected == 0)
                {
                    throw new Exception("No meal type found to update");
                }

                return mealType;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update meal type", ex);
            }
        }

        public async Task<MealType> DeleteAsync(int id, int userId)
        {
            string sql = @"DELETE FROM MealTypes
                           WHERE Id = @Id AND UserId = @UserId;";

            try
            {
                MealType? mealType = await GetByIdAsync(id);

                if (mealType == null || mealType.UserId != userId)
                {
                    throw new Exception("No meal type found to delete");
                }

                var affected = await _db.ExecuteAsync(sql, new { Id = id, UserId = userId });

                if (affected == 0)
                {
                    throw new Exception("No meal type found to delete");
                }

                return mealType;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete meal type", ex);
            }
        }
    }
}
