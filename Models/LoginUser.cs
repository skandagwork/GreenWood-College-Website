using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class LoginUser
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public bool? Active { get; set; }

    public string? PasswordSalt { get; set; }
}
