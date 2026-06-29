using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class ElectiveGroup
{
    public int Id { get; set; }

    public string? ElectiveGroupName { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
