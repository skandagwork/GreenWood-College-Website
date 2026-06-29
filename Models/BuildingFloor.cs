using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class BuildingFloor
{
    public int Id { get; set; }

    public int? BuildingId { get; set; }

    public int? FloorId { get; set; }
}
