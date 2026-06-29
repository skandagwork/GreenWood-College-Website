using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class House
{
    public int Id { get; set; }

    public int? HouseNumber { get; set; }

    public string? HouseName { get; set; }

    public string? HouseDescription { get; set; }
}
