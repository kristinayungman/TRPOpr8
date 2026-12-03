using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pr8Yungman.Models;

public partial class User
{
    [Key]
    public int Id { get; set; }

    public string? Login { get; set; } = string.Empty;

    public string? Role { get; set; } = null!;

    public string? PasswordHash { get; set; } = string.Empty;
}
