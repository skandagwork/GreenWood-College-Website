using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Salary
{
    public int Id { get; set; }

    public int? TransactionId { get; set; }

    public int? Year { get; set; }

    public int? Month { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? StaffId { get; set; }
}
