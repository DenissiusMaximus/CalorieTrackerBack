using System;
using System.Collections.Generic;

namespace CalorieTracker.Models;

public partial class MealEntry
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public decimal WeightGrams { get; set; }

    public int MealTypeId { get; set; }

    public DateTime ConsumedAt { get; set; }
}
