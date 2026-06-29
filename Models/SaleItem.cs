using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class SaleItem
{
    public int Id { get; set; }

    public int? SaleId { get; set; }

    public int? ItemId { get; set; }

    public decimal? Price { get; set; }

    public decimal? Quantity { get; set; }

    public int? UnitId { get; set; }

    public decimal? Amount { get; set; }

    public decimal? Gst { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
