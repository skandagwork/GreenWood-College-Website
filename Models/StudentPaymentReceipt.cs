using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class StudentPaymentReceipt
{
    public int Id { get; set; }

    public int? StudentPaymentId { get; set; }

    public int? ReceiptMasterId { get; set; }

    public int? ReceiptNumber { get; set; }

    public int? YearClassStudentId { get; set; }

    public int? TransactionId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
