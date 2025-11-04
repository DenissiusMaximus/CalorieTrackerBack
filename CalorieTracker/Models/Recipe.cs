using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.Models;

public partial class Recipe : IMealEntryItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "This field is required")]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    [BindNever]
    public int UserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public List<Ingredient> Ingredients { get; set; } = [];
}
