using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class AccountHead
{
    public int Id { get; set; }

    public string? AccountName { get; set; }

    public string? ShortDescription { get; set; }

    public string? LongDescription { get; set; }

    public int? ParentAccId { get; set; }

    public string? AccGrpCode { get; set; }

    public string? AccSubGrpCode { get; set; }

    public int? AccTranTypeId { get; set; }

    public int? DisplayOrder { get; set; }

    public int? ProfitLossId { get; set; }

    public int? BalanceSheetId { get; set; }

    public string? LongDescriptionNoUniCode { get; set; }
}
