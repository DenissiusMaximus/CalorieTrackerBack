using System.Data;
using CalorieTracker.Models;
using Dapper;
using GraphQL;

namespace CalorieTracker.Repositories;

public class MealEntryRepository : IMealEntryRepository
{
    private readonly IDbConnection _db;

    public MealEntryRepository(IDbConnection db)
    {
        _db = db;
    }
    
    public async Task<IEnumerable<MealEntry?>> GetByIdAsync(IEnumerable<int> ids)
    {
        var sql =
            @"SELECT id, user_id AS UserId, meal_type_id AS MealTypeId, consumed_at AS ConsumedAt
            FROM Meal_Entry WHERE id IN @ids";

        return await _db.QueryAsync<MealEntry>(sql, new { ids });
    }

    public async Task<MealEntry?> GetByIdAsync(int id)
    {
        var sql =
            @"SELECT id, user_id AS UserId, meal_type_id AS MealTypeId, consumed_at AS ConsumedAt
            FROM Meal_Entry WHERE id = @id";

        return await _db.QuerySingleOrDefaultAsync<MealEntry>(sql, new { id });
    }

    public async Task<IEnumerable<MealEntry>> GetByUserIdAsync(int userId)
    {
        var sql =
            @"SELECT id, user_id AS UserId, meal_type_id AS MealTypeId, consumed_at AS ConsumedAt
            FROM Meal_Entry WHERE user_id = @userId";

        return await _db.QueryAsync<MealEntry>(sql, new { userId });
    }

    public async Task<IEnumerable<MealEntry?>> GetByDateRange(int userId, DateTime from, DateTime to)
    {
        var sql =
            @"SELECT id, user_id AS UserId, meal_type_id AS MealTypeId, consumed_at AS ConsumedAt
            FROM Meal_Entry
            WHERE user_id = @userId
            AND consumed_at >= @from
            AND consumed_at < DATEADD(day, 1, @to)";

        return await _db.QueryAsync<MealEntry>(sql, new { userId, from, to });
    }
    
    public async Task<IEnumerable<MealEntry>> GetByConsumedAtAsync(int userId, DateTime consumedAt)
    {
        var sql =
            @"SELECT id, user_id AS UserId, meal_type_id AS MealTypeId, consumed_at AS ConsumedAt
            FROM Meal_Entry
            WHERE CAST(consumed_at AS date) = CAST(@consumedAt AS date) AND user_id = @userId";

        return await _db.QueryAsync<MealEntry>(sql, new { consumedAt, userId });
    }
    
    public async Task<IEnumerable<MealEntry>> GetByConsumedAtAsync(int userId, DateTime consumedAt, int? mealTypeId)
    {
        var sql =
            @"SELECT id, user_id AS UserId, meal_type_id AS MealTypeId, consumed_at AS ConsumedAt
            FROM Meal_Entry
            WHERE CAST(consumed_at AS date) = CAST(@consumedAt AS date) AND user_id = @userId AND meal_type_id = @mealTypeId";

        return await _db.QueryAsync<MealEntry>(sql, new { consumedAt, userId, mealTypeId });
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var sql = @"DELETE FROM Meal_Entry WHERE id = @id";

        var rowsAffected = await _db.ExecuteAsync(sql, new { id });

        return rowsAffected > 0;
    }

    public async Task<MealEntry?> CreateAsync(MealEntry mealEntry)
    {
        mealEntry.ConsumedAt = mealEntry.ConsumedAt.Date;

        var sql = @"INSERT INTO Meal_Entry
            VALUES (@userId, @mealTypeId, @consumedAt);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var id = await _db.QuerySingleAsync<int?>(sql, new
        {
            userId = mealEntry.UserId,
            mealTypeId = mealEntry.MealTypeId,
            consumedAt = mealEntry.ConsumedAt
        });

        if (id is null)
            return null;

        mealEntry.Id = id.Value;

        return mealEntry;
    }

    public async Task<MealEntry> UpdateAsync(MealEntry mealEntry)
    {
        var sql = @"UPDATE Meal_Entry
            SET user_id = @userId,
                meal_type_id = @mealTypeId,
                consumed_at = @consumedAt
            WHERE id = @id";

        await _db.ExecuteAsync(sql, new
        {
            id = mealEntry.Id,
            userId = mealEntry.UserId,
            mealTypeId = mealEntry.MealTypeId,
            consumedAt = mealEntry.ConsumedAt
        });

        return mealEntry;
    }
}