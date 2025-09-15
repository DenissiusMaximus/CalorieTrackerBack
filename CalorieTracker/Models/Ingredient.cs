using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace CalorieTracker.Models;

public partial class Ingredient
{
    public int Id { get; set; }

    public int RecipeId { get; set; }

    public int FoodItemId { get; set; }

    [Required]
    public decimal WeightGrams { get; set; }
}
