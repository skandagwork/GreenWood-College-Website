using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Question
{
    public int Id { get; set; }

    public int? ClassId { get; set; }

    public int? SubjectId { get; set; }
}
