using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 

namespace CalorieTracker.Models;

public partial class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "This field is required")]
    [RegularExpression(@"^[\w\.+-]+@([\w-]+\.)+[a-zA-Z]{2,}$", ErrorMessage = "Invalid format")]
    public string Login { get; set; } = null!;

    [Required(ErrorMessage = "This field is required")]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = null!;

    public string? Salt { get; set; }
}
