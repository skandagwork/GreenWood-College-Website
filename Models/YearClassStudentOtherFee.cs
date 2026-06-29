using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassStudentOtherFee
{
    public int Id { get; set; }

    public int? YearClassStudentId { get; set; }

    public int? YearClassFeeId { get; set; }

    public decimal? Amount { get; set; }

    public string? Description { get; set; }
}
