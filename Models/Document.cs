using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Document
{
    public int Id { get; set; }

    public string? DocumentName { get; set; }

    public string? Description { get; set; }

    public string? FilePath { get; set; }

    public bool? Active { get; set; }
}
