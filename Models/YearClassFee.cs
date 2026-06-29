using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassFee
{
    public int Id { get; set; }

    public int? YearClassId { get; set; }

    public int? FeeId { get; set; }

    public decimal? ChargedAmount { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public bool? AllowConcession { get; set; }

    public int? FeeType { get; set; }
}
