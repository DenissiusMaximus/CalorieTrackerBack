using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface IStatisticRepository
{
    Task<List<Statistic>?> GetByDateRangeAsync(int userId, DateTime dateFrom, DateTime dateTo);
    Task<List<Statistic>?> GetByLastYear(int userId);
}