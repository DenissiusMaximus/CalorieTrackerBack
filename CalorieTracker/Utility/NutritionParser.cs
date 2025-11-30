using CalorieTracker.Models;

namespace CalorieTracker.Utility
{
    public static class NutritionParser
    {
        public static decimal GetCalorieAmount(decimal fat, decimal proteint, decimal carb)
        {
            return Math.Round(proteint * 4 + carb * 4 + fat * 9, 2);
        }
        
        public static Nutrient GetNutrientAmount(decimal calorieAmount)
        {
            var protein = calorieAmount * 0.30m / 4;
            var carb = calorieAmount * 0.40m / 4;
            var fat = calorieAmount * 0.30m / 9;
          
            return new Nutrient() { Protein = Math.Round(protein,2), Carbohydrates = Math.Round(carb,2), Fat = Math.Round(fat,2) };
        }

        public static Nutritions? GetNutritions(Calorie? calorie, Nutrient? nutrients)
        {
            if (calorie == null && nutrients == null)
            {
                return null;
            }

            var result = new Nutritions();

            if (nutrients != null && calorie == null)
            {
                result.Fat = nutrients.Fat;
                result.Protein = nutrients.Protein;
                result.Carbohydrates = nutrients.Carbohydrates;
                result.CalorieAmount = GetCalorieAmount(result.Fat, result.Protein, result.Carbohydrates);
            }
            else if (calorie != null && nutrients == null)
            {
                result.CalorieAmount = calorie.CalorieAmount;

                var nutrient = GetNutrientAmount(result.CalorieAmount);
                result.Fat = nutrient.Fat;
                result.Protein = nutrient.Protein;
                result.Carbohydrates = nutrient.Carbohydrates;
            }
            else if (calorie != null && nutrients != null)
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
        
        public static Nutritions NutritionsFromMealEntryItems(List<MealEntryFoodItem> mealEntryFoodItems, List<MealEntryRecipe> mealEntryRecipes)
        {
        
            var nutritions = new Nutritions
            {   
                CalorieAmount = mealEntryFoodItems.Sum(x => x.Nutritions.CalorieAmount *  x.WeightGrams / 100)
                                + mealEntryRecipes.Sum(x => x.Nutritions.CalorieAmount * x.WeightGrams / 100),
            
                Carbohydrates = mealEntryFoodItems.Sum(x => x.Nutritions.Carbohydrates *  x.WeightGrams / 100)
                                + mealEntryRecipes.Sum(x => x.Nutritions.Carbohydrates * x.WeightGrams / 100),
            
                Fat = mealEntryFoodItems.Sum(x => x.Nutritions.Fat *  x.WeightGrams / 100)
                      + mealEntryRecipes.Sum(x => x.Nutritions.Fat * x.WeightGrams / 100),
            
                Protein = mealEntryFoodItems.Sum(x => x.Nutritions.Protein *  x.WeightGrams / 100)
                          + mealEntryRecipes.Sum(x => x.Nutritions.Protein * x.WeightGrams / 100),
                    
            };
        
            return nutritions;
        }
    }
}
