using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class ProfitLoss
{
    public int Id { get; set; }

    public string? GroupName { get; set; }

    public string? GroupNameOtherLang { get; set; }

    public bool? Expenditure { get; set; }

    public bool? Income { get; set; }

    public int? SortOrder { get; set; }

    public string? GroupNameOtherLanguNoUniCode { get; set; }
}
