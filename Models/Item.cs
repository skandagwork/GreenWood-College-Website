using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Item
{
    public int Id { get; set; }

    public string? ItemName { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public int? UnitId { get; set; }

    public int? GstSlabId { get; set; }

    public bool? SaleItem { get; set; }

    public bool? PurchaseItem { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
