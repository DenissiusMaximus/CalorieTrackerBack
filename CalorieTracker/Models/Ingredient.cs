using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CalorieTracker.Models;

public partial class Ingredient
{
    public int Id { get; set; }

    public int RecipeId { get; set; }
    
    public int FoodItemId { get; set; }

    public decimal WeightGrams { get; set; }

    public FoodItem FoodItem { get; set; } = null!;
}
