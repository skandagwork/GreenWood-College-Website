using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class UserRole
{
    public int Id { get; set; }

    public int? LoginUserId { get; set; }

    public int? RoleId { get; set; }

    public bool? Active { get; set; }
}
