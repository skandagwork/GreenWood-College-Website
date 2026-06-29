using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Vendor
{
    public int Id { get; set; }

    public string? VendorName { get; set; }

    public int? ContactPerasonId { get; set; }

    public bool? Favorite { get; set; }

    public bool? Active { get; set; }

    public int? Createdby { get; set; }

    public DateTime? CreatedDate { get; set; }
}
