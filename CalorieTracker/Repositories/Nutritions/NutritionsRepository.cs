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

            if (calorie == null && nutrients == null)
            {
                return null;
            }

            var result = new Nutritions();

            if(nutrients != null && calorie == null)
            {
                result.Fat = nutrients.Fat;
                result.Protein = nutrients.Protein;
                result.Carbohydrates = nutrients.Carbohydrates;
                result.CalorieAmount = Utility.NutritionParser.GetCalorieAmount(result.Fat, result.Protein, result.Carbohydrates);
            }else if(calorie != null && nutrients == null)
            {
                result.CalorieAmount = calorie.CalorieAmount;
                
                var nutrient = Utility.NutritionParser.GetNutrientAmount(result.CalorieAmount);
                result.Fat = nutrient.Fat;
                result.Protein = nutrient.Protein;
                result.Carbohydrates = nutrient.Carbohydrates;
            } else if (calorie != null && nutrients != null)
            {
                result.Fat = nutrients.Fat;
                result.Protein = nutrients.Protein;
                result.Carbohydrates = nutrients.Carbohydrates;
                result.CalorieAmount = calorie.CalorieAmount;
            }
            else
            {
                return null;
            }

            return result;
        }
    }
}
