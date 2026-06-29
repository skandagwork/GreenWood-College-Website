using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Subject
{
    public int Id { get; set; }

    public string? SubjectName { get; set; }

    public string? Description { get; set; }

    public bool? Active { get; set; }

    public string? ColorCode { get; set; }

    public string? SubjectCode { get; set; }

    public int? MarksCardSectionId { get; set; }

    public int? SortOrder { get; set; }
}
