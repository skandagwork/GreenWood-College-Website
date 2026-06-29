using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class BookReturn
{
    public int Id { get; set; }

    public int? BookIssueId { get; set; }

    public int? AppEnumId { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public decimal? PenaltyAmount { get; set; }

    public int? TransactionId { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
