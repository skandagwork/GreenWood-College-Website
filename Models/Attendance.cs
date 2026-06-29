using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Attendance
{
    public int Id { get; set; }

    public int? YearClassStudentId { get; set; }

    public DateTime? AttendanceDate { get; set; }

    public bool? Present { get; set; }

    public string? EmployeeCode { get; set; }

    public string? SerialNumber { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool? MessegeSend { get; set; }
}
