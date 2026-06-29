using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class AcademicYear
{
    public int Id { get; set; }

    public string? YearName { get; set; }

    public string? Description { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public bool? Active { get; set; }

    public int? SortOrder { get; set; }

    public int? PreviousYearId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
