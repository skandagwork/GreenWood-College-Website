using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Room
{
    public int Id { get; set; }

    public int? BuildingFloorId { get; set; }

    public string? RoomNameOrNum { get; set; }

    public string? Description { get; set; }

    public int? RoomSize { get; set; }

    public int? RoomType { get; set; }

    public bool? AirCondition { get; set; }

    public bool? WiFi { get; set; }

    public bool? Television { get; set; }

    public decimal? ChargeAmt { get; set; }
}
