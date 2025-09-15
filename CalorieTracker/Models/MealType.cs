using System;
using System.Collections.Generic;

namespace CalorieTracker.Models;

public partial class MealType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int UserId { get; set; }
}
