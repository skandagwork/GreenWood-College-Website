using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Library
{
    public int Id { get; set; }

    public string? LibraryName { get; set; }

    public string? LibraryNumber { get; set; }

    public string? Location { get; set; }

    public bool? Status { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
