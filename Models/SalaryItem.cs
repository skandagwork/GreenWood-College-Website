using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class SalaryItem
{
    public int Id { get; set; }

    public string? SalaryItemName { get; set; }

    public string? Description { get; set; }

    public bool? Earning { get; set; }

    public bool? Deduction { get; set; }

    public int? PercentOf { get; set; }

    public decimal? Percentage { get; set; }

    public bool? Active { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
