using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface ICalorieLimitRepository
{
    Task<List<CalorieLimit?>> GetByUserId(int userId);
    Task<CalorieLimit?> CreateCalorieLimit(int userId, decimal calorie);
    Task<bool?> DeleteCalorieLimit(int id);
}