using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class PeriodTime
{
    public int Id { get; set; }

    public string? PeriodName { get; set; }

    public string? Description { get; set; }

    public TimeOnly? PeriodStartTime { get; set; }

    public TimeOnly? PeriodEndTime { get; set; }

    public int? SortOrder { get; set; }
}
