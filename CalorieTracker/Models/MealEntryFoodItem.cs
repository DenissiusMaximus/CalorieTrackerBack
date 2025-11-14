using System.Data;
using CalorieTracker.Repositories;
using CalorieTracker.Repositories.Nutrition;

namespace CalorieTracker.Models;

public class MealEntryFoodItem
{
    public FoodItem FoodItem { get; set; }
    public Nutritions Nutritions { get; set; }
    public int FoodEntryId { get; set; }
    public decimal WeightGrams { get; set; }
}