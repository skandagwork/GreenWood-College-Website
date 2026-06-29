using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class RouteStop
{
    public int Id { get; set; }

    public int? RouteId { get; set; }

    public int? StopId { get; set; }

    public TimeOnly? PickupTime { get; set; }

    public TimeOnly? DropTime { get; set; }

    public string? Description { get; set; }
}
