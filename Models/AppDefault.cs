using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class AppDefault
{
    public int Id { get; set; }

    public string? TableName { get; set; }

    public string? ColumnName { get; set; }

    public string? DefaultValue { get; set; }
}
