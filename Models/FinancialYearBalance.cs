using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class FinancialYearBalance
{
    public int Id { get; set; }

    public int? FinancialYearId { get; set; }

    public int? AccountHeadId { get; set; }

    public decimal? ReceiptOpenBal { get; set; }

    public decimal? ReceiptCloseBal { get; set; }

    public decimal? PaymentOpenBal { get; set; }

    public decimal? PaymentCloseBal { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
