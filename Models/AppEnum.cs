using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class AppEnum
{
    public int Id { get; set; }

    public string? GroupName { get; set; }

    public string? DisplayValue { get; set; }

    public string? Description { get; set; }

    public int? SortOrder { get; set; }

    public bool? Active { get; set; }

    public string? ValueCode { get; set; }
}
