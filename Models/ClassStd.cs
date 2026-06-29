using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class ClassStd
{
    public int Id { get; set; }

    public int? ClassNumber { get; set; }

    public string? ClassName { get; set; }

    public string? Location { get; set; }

    public string? StsNumber { get; set; }

    public string? ColorCode { get; set; }

    public DateTime? LastView { get; set; }

    public int? SortOrder { get; set; }
}
