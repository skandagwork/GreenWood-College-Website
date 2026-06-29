using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Staff
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? RoleId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public decimal? Salary { get; set; }

    public int? HistoryId { get; set; }

    public bool? Active { get; set; }

    public string? EmpNumber { get; set; }

    public string? Qualification { get; set; }

    public string? Photo { get; set; }

    public string? ColorCode { get; set; }

    public int? BankId { get; set; }

    public int? StaffTypeId { get; set; }

    public int? StaffGrade { get; set; }
}
