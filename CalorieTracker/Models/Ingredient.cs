using System;
using System.Collections.Generic;

namespace CalorieTracker.Models;

public partial class Ingredient
{
    public int Id { get; set; }

    public int RecipeId { get; set; }

    public int FoodItemId { get; set; }

    public decimal WeightGrams { get; set; }
}
