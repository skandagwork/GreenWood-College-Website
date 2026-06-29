using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class OrgEvent
{
    public int Id { get; set; }

    public string? EventName { get; set; }

    public string? Description { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool? ShowOnDashboard { get; set; }

    public bool? Active { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? EventTypeId { get; set; }

    public bool? Paid { get; set; }
}
