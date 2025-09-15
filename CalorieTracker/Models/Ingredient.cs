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

    [Range(1, 10000, ErrorMessage = "Weight must be between 1 and 10000 grams")]
    public decimal WeightGrams { get; set; }
}
