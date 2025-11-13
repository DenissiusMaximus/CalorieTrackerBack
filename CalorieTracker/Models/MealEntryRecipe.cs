using System.Data;
using CalorieTracker.Repositories;
using CalorieTracker.Repositories.Nutrition;

namespace CalorieTracker.Models;

public class MealEntryRecipe
{
    public Recipe Recipe { get; set; }
    public Nutritions Nutritions { get; set; }
    public int RecipeEntryId { get; set; }
    public decimal WeightGrams { get; set; }
}