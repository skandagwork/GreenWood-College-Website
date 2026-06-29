using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class BankTransaction
{
    public int Id { get; set; }

    public int? OrgAccountId { get; set; }

    public DateTime? TransactionDate { get; set; }

    public decimal? Amount { get; set; }

    public int? TransactionTypeId { get; set; }

    public int? PaymentMethodId { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
