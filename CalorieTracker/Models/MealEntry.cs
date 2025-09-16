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
    
    public decimal WeightGrams { get; set; }
    
    public int MealTypeId { get; set; }
    
    public DateTime ConsumedAt { get; set; }
}
