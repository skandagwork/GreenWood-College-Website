using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class PurchaseItem
{
    public int Id { get; set; }

    public int? PurchaseId { get; set; }

    public int? ItemId { get; set; }

    public decimal? Price { get; set; }

    public decimal? Quantity { get; set; }

    public int? UnitId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
