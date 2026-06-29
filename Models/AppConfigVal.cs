using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class AppConfigVal
{
    public int Id { get; set; }

    public string? ConfigKey { get; set; }

    public string? Description { get; set; }

    public string? ValString { get; set; }

    public int? ValInt { get; set; }

    public decimal? ValDecimal { get; set; }

    public decimal? ValMoney { get; set; }

    public DateTime? ValDate { get; set; }

    public bool? ValBool { get; set; }
}
