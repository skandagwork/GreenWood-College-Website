using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class BookIssue
{
    public int Id { get; set; }

    public int? LibraryId { get; set; }

    public int? BookId { get; set; }

    public int? YearClassStudentId { get; set; }

    public int? StaffId { get; set; }

    public string? LibraryCardNumber { get; set; }

    public DateOnly? IssueDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool? Status { get; set; }
}
