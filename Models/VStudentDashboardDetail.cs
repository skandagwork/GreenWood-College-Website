using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class VStudentDashboardDetail
{
    public int? YearClassStudentId { get; set; }

    public int? StudentId { get; set; }

    public string? StudentNo { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public int? Gender { get; set; }

    public string? ClassName { get; set; }

    public int? ClassNumber { get; set; }

    public int? RollNo { get; set; }

    public string? FatherName { get; set; }

    public string? FatherPhoneNo { get; set; }

    public decimal? PaidAmount { get; set; }

    public decimal? BalanceAmount { get; set; }

    public bool? Active { get; set; }
}
