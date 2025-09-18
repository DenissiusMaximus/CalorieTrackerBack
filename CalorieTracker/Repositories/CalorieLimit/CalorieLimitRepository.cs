using System.Data;
using CalorieTracker.Models;
using Dapper;

namespace CalorieTracker.Repositories;

public class CalorieLimitRepository : ICalorieLimitRepository
{
    private IDbConnection _db;
    
    public CalorieLimitRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<CalorieLimit?> GetByUserId(int userId)
    {
        try
        {
            // using var connection = _dataAccess.GetConnection();
            var sql = "SELECT id, calorie, created_at AS CreatedAt FROM Calorie_Limit WHERE user_id = @userId";

            var result = await _db.QueryFirstOrDefaultAsync<CalorieLimit>(sql, new { userId });
            
            return result;  
        }
        catch
        {
            throw new Exception("Failed create user");
        }
    }
    
    public async Task<CalorieLimit?> CreateCalorieLimit(int userId, decimal calorie)
    {
        try
        {
            // using var connection = _dataAccess.GetConnection();
            var sql = "INSERT INTO Calorie_Limit (user_id, calorie) VALUES (@userId, @calorie)";
            
            var result = await _db.ExecuteAsync(sql, new { userId, calorie });
            
            return result > 0 ? await GetByUserId(userId) : null;
        }
        catch
        {
            throw new Exception("Failed create user");
        }
    }
}