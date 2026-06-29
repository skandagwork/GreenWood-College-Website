using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class BalanceSheet
{
    public int Id { get; set; }

    public string? GroupName { get; set; }

    public string? GroupNameOtherLang { get; set; }

    public string? BsGrpCode { get; set; }

    public bool? Liability { get; set; }

    public bool? Asset { get; set; }

    public int? SortOrder { get; set; }

    public string? GroupNameOtherLangNoUniCode { get; set; }
}
