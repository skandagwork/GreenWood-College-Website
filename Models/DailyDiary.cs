using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class DailyDiary
{
    public int Id { get; set; }

    public int? StaffId { get; set; }

    public DateTime? DairyDate { get; set; }

    public string? Description { get; set; }

    public int? YearClassSubjectId { get; set; }
}
