using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class AssignmentSubmission
{
    public int Id { get; set; }

    public int? StudentId { get; set; }

    public int? AssignmentId { get; set; }

    public string? FilePath { get; set; }

    public int? Status { get; set; }

    public int? Marks { get; set; }

    public int? Grade { get; set; }

    public string? Remarks { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
