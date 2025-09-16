using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Models;

public partial class Nutrient
{
    public int Id { get; set; }

    public decimal Fat { get; set; }

    public decimal Protein { get; set; }

    public decimal Carbohydrates { get; set; }

    public int FoodItemId { get; set; }
}
