using CalorieTracker.Models;
using CalorieTracker.Utility;

namespace CalorieTracker.Repositories;

public class StatisticRepository(
    IMealEntryFullRepository mealEntryFullRepo,
    IMealEntryRepository mealEntryRepo,
    IFoodEntryRepository foodEntryRepo,
    IRecipeEntryRepository recipeEntryRepo) : IStatisticRepository
{
    public async Task<List<Statistic>?> GetByDateRangeAsync(int userId, DateTime dateFrom, DateTime dateTo)
    {
        var mealEntries = await mealEntryRepo.GetByDateRange(userId, dateFrom, dateTo);
        
        var ids = mealEntries.Select(x => x.Id).ToList();

        return await GetNutritionsByIdAsync(userId, ids);
    }

    private async Task<List<Statistic>?> GetNutritionsByIdAsync(int userId, IEnumerable<int> ids)
    {
        var idList = ids.ToList();
        
        var foodEntries = await foodEntryRepo.GetByMealEntryIdAsync(idList, userId);
        var recipeEntries = await recipeEntryRepo.GetByMealEntryIdAsync(idList, userId);
        
        var foodProjected = foodEntries.Select(f => new 
        {
            Date = f.MealEntryConsumedAt.Date,
            f.NutritionCalorieAmount,
            f.NutritionProtein,
            f.NutritionCarbohydrates,
            f.NutritionFat
        });

        var recipeProjected = recipeEntries.Select(r => new 
        {
            Date = r.MealEntryConsumedAt.Date,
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
                    Protein       = g.Sum(x => x.NutritionProtein ?? 0),
                    Carbohydrates = g.Sum(x => x.NutritionCarbohydrates ?? 0),
                    Fat           = g.Sum(x => x.NutritionFat ?? 0)
                }
            );
        
        var statisticList = new List<Statistic>();

        foreach (var (date, nutritions) in nutritionsByDate)
        {
            statisticList.Add(new Statistic
            {
                Date = date,
                Nutritions = nutritions
            });
        }

        return statisticList;
    }
}