using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class EditHistory
{
    public int Id { get; set; }

    public int? EditId { get; set; }

    public int? AppModuleId { get; set; }

    public string? Reason { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedDate { get; set; }
}
