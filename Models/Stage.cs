using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Stage
{
    public int Id { get; set; }

    public string? StageName { get; set; }

    public string? Description { get; set; }

    public decimal? ChargeAmt { get; set; }
}
