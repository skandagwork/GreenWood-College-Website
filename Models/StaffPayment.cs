using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class StaffPayment
{
    public int Id { get; set; }

    public int? AccountHeadId { get; set; }

    public int? YearId { get; set; }

    public int? StaffId { get; set; }

    public int? TransactionId { get; set; }

    public string? Description { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }
}
