using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Chapter
{
    public int Id { get; set; }

    public int? SubjectId { get; set; }

    public string? ChapterNo { get; set; }

    public string? ChapterTitle { get; set; }

    public string? Description { get; set; }

    public bool? Active { get; set; }

    public int? CreatedBy { get; set; }

    public DateOnly? CreatedDate { get; set; }
}
