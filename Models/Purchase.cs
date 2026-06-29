using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Purchase
{
    public int Id { get; set; }

    public int? VendorId { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
