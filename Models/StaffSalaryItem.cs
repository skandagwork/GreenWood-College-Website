using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class StaffSalaryItem
{
    public int Id { get; set; }

    public int? StaffId { get; set; }

    public int? SalaryItemId { get; set; }

    public decimal? Amount { get; set; }

    public bool? Active { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
