using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class OrgAccount
{
    public int Id { get; set; }

    public int? BankId { get; set; }

    public int? AccountHeadId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public decimal? Balance { get; set; }

    public bool? Active { get; set; }
}
