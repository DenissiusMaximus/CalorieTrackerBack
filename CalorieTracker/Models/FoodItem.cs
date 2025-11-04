using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Models;

public partial class FoodItem : IMealEntryItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "The name of food is required")]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    [BindNever]
    public int? UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? ExternalId { get; set; }
}
