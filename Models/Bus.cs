using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Bus
{
    public int Id { get; set; }

    public string? BusRegNo { get; set; }

    public string? Make { get; set; }

    public string? Model { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public decimal? PurchaseAmount { get; set; }

    public bool? GpsTracking { get; set; }

    public bool? CcCamera { get; set; }

    public bool? AirConditioner { get; set; }

    public string? TrackingUrl { get; set; }
}
