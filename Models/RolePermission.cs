using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class RolePermission
{
    public int Id { get; set; }

    public int? RoleId { get; set; }

    public int? ControllerId { get; set; }

    public int? ActionId { get; set; }

    public bool? Active { get; set; }
}
