using CalorieTracker.Models;
using Dapper;
using GraphQL;
using GraphQLParser;
using System.Collections.Generic;
using System.Data;

namespace CalorieTracker.Repositories;

public class CalorieLimitRepository : ICalorieLimitRepository
{
    private IDbConnection _db;

    public CalorieLimitRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<List<CalorieLimit>> GetByUserId(int userId)
    {
        var sql = "SELECT id, calorie, created_at AS CreatedAt FROM Calorie_Limit WHERE user_id = @userId";

        var result = (await _db.QueryAsync<CalorieLimit>(sql, new { userId })).ToList();

        return result;
    }

    public async Task<CalorieLimit?> GetById(int id)
    {
        var sql = "SELECT id, calorie, created_at AS CreatedAt FROM Calorie_Limit WHERE id = @id";

        var result = await _db.QueryFirstOrDefaultAsync<CalorieLimit>(sql, new { id });

        return result;
    }

    public async Task<CalorieLimit?> CreateCalorieLimit(int userId, decimal calorie)
    {
        var sql = "INSERT INTO Calorie_Limit (user_id, calorie) OUTPUT INSERTED.id VALUES (@userId, @calorie) ";

        var result = await _db.ExecuteScalarAsync<int>(sql, new { userId, calorie });

        return await GetById(result);
    }

    public async Task<bool> DeleteCalorieLimit(int id)
    {
        var sql = "DELETE FROM Calorie_Limit WHERE id = @id";

        var result = await _db.ExecuteAsync(sql, new { id });

        return result > 0;

    }
    public async Task<CalorieLimit?> GetByDate(DateTime date, int userId)
    {
        var sql = @"SELECT TOP 1 id, calorie, created_at AS CreatedAt 
            FROM Calorie_Limit 
            WHERE user_id = @userId AND created_at <= @date
            ORDER BY created_at DESC";

        var result = await _db.QueryFirstOrDefaultAsync<CalorieLimit>(sql, new { userId, date });
        
        if(result == null)
        {
            var firstLimitSql = @"SELECT TOP 1 id, calorie, created_at AS CreatedAt
                FROM Calorie_Limit
                WHERE user_id = @userId
                ORDER BY created_at ASC";
            result = await _db.QueryFirstOrDefaultAsync<CalorieLimit>(firstLimitSql, new { userId });
        }
        return result;
    }
}