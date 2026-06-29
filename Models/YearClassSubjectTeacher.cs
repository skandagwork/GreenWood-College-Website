using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassSubjectTeacher
{
    public int Id { get; set; }

    public int? YearClassSubjectId { get; set; }

    public int? TeacherId { get; set; }

    public bool? IsClassTeacher { get; set; }

    public bool? Active { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }
}
