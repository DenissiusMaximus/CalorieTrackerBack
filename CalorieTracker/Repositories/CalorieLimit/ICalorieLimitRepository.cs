using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface ICalorieLimitRepository
{
    Task<CalorieLimit?> GetByUserId(int userId);
    Task<CalorieLimit?> CreateCalorieLimit(int userId, decimal calorie);
}