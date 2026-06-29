using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class OnlinePayment
{
    public int Id { get; set; }

    public int? YearClassStudentId { get; set; }

    public string? OrderId { get; set; }

    public DateTime? OrderDate { get; set; }

    public decimal? Amount { get; set; }

    public string? PaymentId { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? PaymentMethod { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public bool? Paid { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool? Applied { get; set; }
}
