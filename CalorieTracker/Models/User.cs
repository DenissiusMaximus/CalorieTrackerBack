using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 

namespace CalorieTracker.Models;

public partial class User
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Salt { get; set; }
}
