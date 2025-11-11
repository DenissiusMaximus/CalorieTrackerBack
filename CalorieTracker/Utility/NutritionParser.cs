using CalorieTracker.Models;

namespace CalorieTracker.Utility
{
    public static class NutritionParser
    {
        public static decimal GetCalorieAmount(decimal fat, decimal proteint, decimal carb)
        {
            return proteint * 4 + carb * 4 + fat * 9;
        }
        public static Nutrient GetNutrientAmount(decimal calorieAmount)
        {
            var proteinCalorie = calorieAmount * 0.30m;
            var carbCalorie = calorieAmount * 0.40m;
            var fatCalorie = calorieAmount * 0.30m;

            var protein = proteinCalorie / 4;
            var carb = carbCalorie / 4;
            var fat = fatCalorie / 9;
            return new Nutrient() { Protein = protein, Carbohydrates = carb, Fat = fat };
        }
    }
}
