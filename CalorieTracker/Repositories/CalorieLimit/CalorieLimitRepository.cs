using CalorieTracker.Data;
using CalorieTracker.Models;
using Dapper;

namespace CalorieTracker.Repositories;

public class CalorieLimitRepository : ICalorieLimitRepository
{
    private DataAccess _dataAccess;
    
    public CalorieLimitRepository(DataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public async Task<CalorieLimit?> GetByUserId(int userId)
    {
        using var connection = _dataAccess.GetConnection();
        var sql = "SELECT id, calorie, created_at AS CreatedAt FROM Calorie_Limit WHERE user_id = @userId";

        var result = await connection.QueryFirstOrDefaultAsync<CalorieLimit>(sql, new { userId });
        
        return result;  
    }
    
    public async Task<CalorieLimit?> CreateCalorieLimit(int userId, decimal calorie)
    {
        using var connection = _dataAccess.GetConnection();
        var sql = "INSERT INTO Calorie_Limit (user_id, calorie) VALUES (@userId, @calorie)";
        
        var result = await connection.ExecuteAsync(sql, new { userId, calorie });
        
        return result > 0 ? await GetByUserId(userId) : null;
    }
}