using System;
using System.Collections.Generic;

namespace CalorieTracker.Models;

public partial class FoodItem
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? ExternalId { get; set; }
}
