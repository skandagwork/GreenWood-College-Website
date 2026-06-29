using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Sale
{
    public int Id { get; set; }

    public int? CustomerId { get; set; }

    public int? InvoiceNo { get; set; }

    public DateTime? SaleDate { get; set; }

    public decimal? SubTotal { get; set; }

    public decimal? SgstTotal { get; set; }

    public decimal? CgstTotal { get; set; }

    public decimal? DiscountPercentage { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? TotalAmount { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
