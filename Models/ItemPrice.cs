using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class ItemPrice
{
    public int Id { get; set; }

    public int? ItemId { get; set; }

    public decimal? Price { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public bool? Active { get; set; }
}
