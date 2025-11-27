using CalorieTracker.Models;
using CalorieTracker.Repositories.Nutrition;
using System.Data;

namespace CalorieTracker.Repositories
{
    public class NutritionsRepository: INutritionsRepository
    {
        private readonly INutritionRepository<Calorie> _calorieRepository;
        private readonly INutritionRepository<Nutrient> _nutrientRepository;

        public NutritionsRepository(INutritionRepository<Calorie> calorieRepository, INutritionRepository<Nutrient> nutrientRepository)
        {
            _calorieRepository = calorieRepository;
            _nutrientRepository = nutrientRepository;
        }

        public async Task<Nutritions?> GetByFoodItemIdAsync(int foodItemId)
        {
            var calorie = await _calorieRepository.GetByFoodItemIdAsync(foodItemId);
            var nutrients = await _nutrientRepository.GetByFoodItemIdAsync(foodItemId);

            return Utility.NutritionParser.GetNutritions(calorie, nutrients);
        }

        public async Task<IDictionary<int, Nutritions>> GetByFoodItemIdsAsync(IEnumerable<int> foodItemIds, CancellationToken ct)
        {
            var ids = foodItemIds.Distinct().ToArray();

            var caloriesTask = _calorieRepository.GetByFoodItemIdsAsync(ids, ct);
            var nutrientsTask = _nutrientRepository.GetByFoodItemIdsAsync(ids, ct);

            await Task.WhenAll(caloriesTask, nutrientsTask);

            var calories = caloriesTask.Result;
            var nutrients = nutrientsTask.Result;

            var result = new Dictionary<int, Nutritions>();

            foreach (var id in ids) 
            {
                calories.TryGetValue(id, out var cal);
                nutrients.TryGetValue(id, out var nut);

                var nutritions = Utility.NutritionParser.GetNutritions(cal, nut);

                if (nutritions == null)
                {
                    continue;
                }

                result[id] = nutritions;
            }

            return result;
        }
    }
}
