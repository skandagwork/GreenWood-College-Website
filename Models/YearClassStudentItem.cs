using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassStudentItem
{
    public int Id { get; set; }

    public int? YearClassStudentId { get; set; }

    public int? YearClassItemId { get; set; }

    public decimal? Quantity { get; set; }

    public decimal? Amount { get; set; }

    public DateTime? SaleDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
