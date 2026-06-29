using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Assignment
{
    public int Id { get; set; }

    public int? TeacherId { get; set; }

    public int? YearClassSubjectId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? FilePath { get; set; }

    public int? MaxMarks { get; set; }

    public bool? Active { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? AssignmentDate { get; set; }
}
