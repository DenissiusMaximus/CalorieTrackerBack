using System;
using System.Collections.Generic;

namespace CalorieTracker.Models;

public partial class FoodEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public int FoodItemId { get; set; }

    public int MealEntryId { get; set; }
    
    public decimal WeightGrams { get; set; }
}
