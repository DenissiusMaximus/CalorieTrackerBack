using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CalorieTracker.Models;

public partial class MealType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "This field is required")]
    [MaxLength(50)]
    public string Name { get; set; } = null!;
    
    [BindNever]
    public int UserId { get; set; }
}
