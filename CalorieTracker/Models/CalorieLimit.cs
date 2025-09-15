using System;
using System.Collections.Generic;

namespace CalorieTracker.Models;

public partial class CalorieLimit
{
    public int Id { get; set; }

    public decimal Calorie { get; set; }

    public int UserId { get; set; }

    public DateTime? CreatedAt { get; set; }
}
