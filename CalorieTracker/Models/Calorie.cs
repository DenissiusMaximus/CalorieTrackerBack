using System;
using System.Collections.Generic;

namespace CalorieTracker.Models;

public partial class Calorie
{
    public int Id { get; set; }

    public decimal CalorieAmount { get; set; }

    public int FoodItemId { get; set; }
}
