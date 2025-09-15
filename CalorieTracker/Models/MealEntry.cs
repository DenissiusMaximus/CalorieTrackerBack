using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CalorieTracker.Models;

public partial class MealEntry
{
    public int Id { get; set; }
    
    [BindNever]
    public int UserId { get; set; }
    
    [Range(1, 20000, ErrorMessage = "Weight must be between 1 and 20000 grams")]
    public decimal WeightGrams { get; set; }
    
    public int MealTypeId { get; set; }
    
    public DateTime ConsumedAt { get; set; }
}
