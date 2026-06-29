using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class ReceiptMaster
{
    public int Id { get; set; }

    public string? ReceiptName { get; set; }

    public string? Description { get; set; }

    public int? ReceiptCode { get; set; }

    public string? ReceiptDisplay { get; set; }

    public int? NumberOfCopy { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
