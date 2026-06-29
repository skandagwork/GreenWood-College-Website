using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class VFeeReceiptDetail
{
    public int? ReceiptId { get; set; }

    public int? ReceiptNumber { get; set; }

    public DateTime? ReceiptDate { get; set; }

    public int? YearClassStudentId { get; set; }

    public string? StudentName { get; set; }

    public string? ClassName { get; set; }

    public string? FeeName { get; set; }

    public decimal? AmountPaid { get; set; }

    public decimal? ConcessionApplied { get; set; }

    public string? PaymentDescription { get; set; }
}
