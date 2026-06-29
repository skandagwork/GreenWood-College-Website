using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassSubject
{
    public int Id { get; set; }

    public int? YearClassId { get; set; }

    public int? SubjectId { get; set; }
}
