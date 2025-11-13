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
    }
}
