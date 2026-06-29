using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassItem
{
    public int Id { get; set; }

    public int? YearClassId { get; set; }

    public int? ItemId { get; set; }

    public decimal? Quantity { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
