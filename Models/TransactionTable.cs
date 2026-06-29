using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class TransactionTable
{
    public int Id { get; set; }

    public int? YearClassStudentId { get; set; }

    public int? StaffId { get; set; }

    public int? AccountHeadId { get; set; }

    public DateOnly? TransactionDate { get; set; }

    public string? VoucherNo { get; set; }

    public decimal? Amount { get; set; }

    public int? TransactionTypeId { get; set; }

    public int? ModTransactionTypeId { get; set; }

    public int? PaymentMethodId { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? OrgAccountId { get; set; }

    public int? TranReferId { get; set; }

    public int? InvoiceNo { get; set; }
}
