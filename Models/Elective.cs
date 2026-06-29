using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Elective
{
    public int Id { get; set; }

    public int? ElectiveGroupId { get; set; }

    public string? ElectiveName { get; set; }

    public string? Description { get; set; }

    public int? SortOrder { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
