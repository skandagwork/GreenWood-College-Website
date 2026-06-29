using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class FeeMaster
{
    public int Id { get; set; }

    public string? FeeName { get; set; }

    public string? FeeDescription { get; set; }

    public int? ReceiptId { get; set; }

    public int? SortOrder { get; set; }

    public string? FeeCode { get; set; }

    public string? FeeSubCode { get; set; }

    public bool? Active { get; set; }
}
