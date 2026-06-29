using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class ElectiveSubject
{
    public int Id { get; set; }

    public int? ElectiveId { get; set; }

    public int? SubjectId { get; set; }
}
