using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClass
{
    public int Id { get; set; }

    public int? YearId { get; set; }

    public int? SchoolId { get; set; }

    public int? ClassId { get; set; }
}
