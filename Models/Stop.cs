using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Stop
{
    public int Id { get; set; }

    public int? StageId { get; set; }

    public string? StopName { get; set; }

    public string? Description { get; set; }

    public int? SortOrder { get; set; }
}
