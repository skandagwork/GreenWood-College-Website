using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Book
{
    public int Id { get; set; }

    public int? LibraryId { get; set; }

    public string? BookName { get; set; }

    public int? BookNumber { get; set; }

    public string? Author { get; set; }

    public decimal? Price { get; set; }

    public DateOnly? PublishDate { get; set; }

    public decimal? Quantity { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
