using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Teacher
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public string? TeacherPhoto { get; set; }

    public string? ColorCode { get; set; }

    public int? StaffId { get; set; }
}
