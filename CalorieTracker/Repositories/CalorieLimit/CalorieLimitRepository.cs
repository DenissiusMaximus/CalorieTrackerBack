using System.Data;
using CalorieTracker.Models;
using Dapper;
using GraphQL;

namespace CalorieTracker.Repositories;

public class CalorieLimitRepository : ICalorieLimitRepository
{
    private IDbConnection _db;
    
    public CalorieLimitRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<List<CalorieLimit?>> GetByUserId(int userId)
    {
        try
        {
            var sql = "SELECT id, calorie, created_at AS CreatedAt FROM Calorie_Limit WHERE user_id = @userId";

            var result = (await _db.QueryAsync<CalorieLimit>(sql, new { userId })).ToList();
            
            return result;  
        }
        catch
        {
            throw new ExecutionError("Failed get calorie limit");
        }
    }
    
    public async Task<CalorieLimit> GetById(int id)
    {
        try
        {
            var sql = "SELECT id, calorie, created_at AS CreatedAt FROM Calorie_Limit WHERE id = @id";

            var result = await _db.QuerySingleOrDefaultAsync<CalorieLimit>(sql, new { id });
            
            return result;  
        }
        catch
        {
            throw new ExecutionError("Failed get calorie limit");
        }
    }
    
    public async Task<CalorieLimit?> CreateCalorieLimit(int userId, decimal calorie)
    {
        try
        {
            var sql = "INSERT INTO Calorie_Limit (user_id, calorie) VALUES (@userId, @calorie)";
            
            var result = await _db.ExecuteAsync(sql, new { userId, calorie });
            
            return result > 0 ? await GetById(result) : null;
        }
        catch
        {
            throw new ExecutionError("Failed create calorie limit");
        }
    }

    public async Task<bool?> DeleteCalorieLimit(int id)
    {
        try
        {
            var sql = "DELETE FROM Calorie_Limit WHERE id = @id";
            
            var result = await _db.ExecuteAsync(sql, new { id });
            
            return result > 0;
        }
        catch
        {
            throw new ExecutionError("Failed delete calorie limit");
        }
    }
}