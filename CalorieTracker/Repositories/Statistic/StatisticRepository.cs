using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public class StatisticRepository(
    IMealEntryFullRepository mealEntryFullRepo,
    IMealEntryRepository mealEntryRepo,
    IFoodEntryRepository foodEntryRepo,
    IRecipeEntryRepository recipeEntryRepo,
    ICalorieLimitRepository calorieLimitRepository) : IStatisticRepository
{
    public async Task<List<Statistic>?> GetByDateRangeAsync(int userId, DateTime dateFrom, DateTime dateTo)
    {
        var mealEntries = await mealEntryRepo.GetByDateRange(userId, dateFrom, dateTo);

        var ids = mealEntries.Select(x => x.Id).ToList();

        return await GetNutritionsByIdAsync(userId, ids);
    }

    public async Task<List<Statistic>?> GetByLastYear(int userId)
    {
        var dateFrom = DateTime.Now.AddYears(-1);
        var dateTo = DateTime.Now;

        var rangeStatistic = await GetByDateRangeAsync(userId, dateFrom, dateTo);

        Dictionary<int, Nutritions> nutritionsByMonth = new();

        foreach (var statistic in rangeStatistic)
        {
            if(!nutritionsByMonth.ContainsKey(statistic.Date.Month))
                nutritionsByMonth.Add(statistic.Date.Month, new());
            
            nutritionsByMonth[statistic.Date.Month].CalorieAmount += statistic.Nutritions.CalorieAmount;
            nutritionsByMonth[statistic.Date.Month].Protein += statistic.Nutritions.Protein;
            nutritionsByMonth[statistic.Date.Month].Carbohydrates += statistic.Nutritions.Carbohydrates;
            nutritionsByMonth[statistic.Date.Month].Fat += statistic.Nutritions.Fat;
        }

        return nutritionsByMonth?.Select(x => new Statistic
            { Date = new DateTime(DateTime.Now.Year, x.Key, 1), Nutritions = x.Value }).ToList();
    }

    private async Task<List<Statistic>?> GetNutritionsByIdAsync(int userId, IEnumerable<int> ids)
    {
        var idList = ids.ToList();

        var foodEntries = await foodEntryRepo.GetByMealEntryIdAsync(idList, userId);
        var recipeEntries = await recipeEntryRepo.GetByMealEntryIdAsync(idList, userId);
        var calorieLimits = await calorieLimitRepository.GetByUserId(userId);

        var foodProjected = foodEntries.Select(f => new
        {
            f.MealEntryConsumedAt.Date,
            f.NutritionCalorieAmount,
            f.NutritionProtein,
            f.NutritionCarbohydrates,
            f.NutritionFat
        });

        var recipeProjected = recipeEntries.Select(r => new
        {
            r.MealEntryConsumedAt.Date,
            r.NutritionCalorieAmount,
            r.NutritionProtein,
            r.NutritionCarbohydrates,
            r.NutritionFat
        });

        var all = foodProjected.Concat(recipeProjected);

        var nutritionsByDate = all
            .GroupBy(x => x.Date)
            .ToDictionary(
                g => g.Key,
                g => new Nutritions
                {
                    CalorieAmount = g.Sum(x => x.NutritionCalorieAmount ?? 0),
                    Protein = g.Sum(x => x.NutritionProtein ?? 0),
                    Carbohydrates = g.Sum(x => x.NutritionCarbohydrates ?? 0),
                    Fat = g.Sum(x => x.NutritionFat ?? 0)
                }
            );

        var statisticList = new List<Statistic>();

        foreach (var (date, nutritions) in nutritionsByDate)
        {
            var calorieLimit = calorieLimits
                .FirstOrDefault(x => x.CreatedAt != null && x.CreatedAt.Value.Date == date.Date);
            
            statisticList.Add(new Statistic
            {
                Date = date,
                Nutritions = nutritions,
                CalorieLimit = calorieLimit?.Calorie
            });
        }

        return statisticList;
    }
}