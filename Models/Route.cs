using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Route
{
    public int Id { get; set; }

    public string? RouteNumber { get; set; }

    public string? Description { get; set; }

    public int? BusId { get; set; }

    public int? DriverId { get; set; }

    public int? CoordinatorId { get; set; }
}
