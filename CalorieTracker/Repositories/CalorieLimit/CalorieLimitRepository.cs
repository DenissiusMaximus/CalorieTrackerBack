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
}