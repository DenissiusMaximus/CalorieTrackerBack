using System;
using System.Collections.Generic;

namespace CalorieTracker.Models;

public partial class Recipe
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int UserId { get; set; }

    public DateTime? CreateAt { get; set; }
}
