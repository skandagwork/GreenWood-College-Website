using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Role
{
    public int Id { get; set; }

    public string? RoleName { get; set; }

    public string? RoleCode { get; set; }

    public string? Description { get; set; }
}
