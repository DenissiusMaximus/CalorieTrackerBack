using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Models;

public partial class Nutrient
{
    public int Id { get; set; }

    [Range(0, 1000, ErrorMessage = "Fat must be between 0 and 1000 grams")]
    public decimal Fat { get; set; }

    [Range(0, 1000, ErrorMessage = "Protein must be between 0 and 1000 grams")]
    public decimal Protein { get; set; }

    [Range(0, 1000, ErrorMessage = "Carbohydrates must be between 0 and 1000 grams")]
    public decimal Carbohydrates { get; set; }

    public int FoodItemId { get; set; }
}
