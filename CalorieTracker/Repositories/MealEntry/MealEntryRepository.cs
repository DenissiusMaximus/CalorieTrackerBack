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

    public async Task<MealEntry> GetById(int id)
    {
        try
        {
            if (_db.State != ConnectionState.Open)
            {
                _db.Open();
            }
            
            var sql = @"SELECT id, user_id AS UserId, weight_grams AS WeightGrams, meal_type_id AS MealTypeId, consumed_at AS ConsumedAt
                FROM Meal_Entry WHERE id = @id";

            return await _db.QuerySingleOrDefaultAsync<Models.MealEntry>(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new ExecutionError("Error get by id", ex);
        }
    }

    public async Task<IEnumerable<MealEntry>> GetByUserId(int id)
    {
        try
        {
            if (_db.State != ConnectionState.Open)
            {
                _db.Open();
            }
            
            var sql = @"SELECT id, user_id AS UserId, weight_grams AS WeightGrams, meal_type_id AS MealTypeId, consumed_at AS ConsumedAt
                FROM Meal_Entry WHERE user_id = @id";

            return await _db.QueryAsync<MealEntry>(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new ExecutionError("Error get bu user id", ex);
        }
    }

    public async Task<MealEntry> GetByConsumedAt(DateTime consumedAt)
    {
        try
        {
            if (_db.State != ConnectionState.Open)
            {
                _db.Open();
            }
            
            var sql = @"SELECT id, user_id AS UserId, weight_grams AS WeightGrams, meal_type_id AS MealTypeId, consumed_at AS ConsumedAt
                FROM Meal_Entry WHERE consumed_at = @consumedAt";

            return await _db.QuerySingleOrDefaultAsync<MealEntry>(sql, new { consumedAt });
        }
        catch (Exception ex)
        {
            throw new ExecutionError("Error get by consumed at", ex);
        }
    }
    
    public async Task<MealEntry> Create(MealEntry mealEntry)
    {
        try
        {
            if (_db.State != ConnectionState.Open)
            {
                _db.Open();
            }
            
            var sql = @"INSERT INTO Meal_Entry
                VALUES (@userId, @weightGrams, @mealTypeId, @consumedAt)";

            var id = await _db.ExecuteAsync(sql, new
            {
                userId = mealEntry.UserId,
                weightGrams = mealEntry.WeightGrams,
                mealTypeId = mealEntry.MealTypeId,
                consumedAt = mealEntry.ConsumedAt
            });

            mealEntry.Id = id;

            return mealEntry;
        }
        catch (Exception ex)
        {
            throw new ExecutionError("Error creating meal entry", ex);
        }
    }
}