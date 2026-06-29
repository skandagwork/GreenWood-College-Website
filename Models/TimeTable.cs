using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class TimeTable
{
    public int Id { get; set; }

    public int? PeriodTimeId { get; set; }

    public int? YearClassSubjectTeacherId { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? WeekDayId { get; set; }
}
