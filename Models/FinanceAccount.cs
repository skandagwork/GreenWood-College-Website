using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class FinanceAccount
{
    public int Id { get; set; }

    public string? AccountHead { get; set; }

    public string? Description { get; set; }

    public bool? Active { get; set; }

    public int? ParentAccountId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
