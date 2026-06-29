using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class StudentFeeConcession
{
    public int Id { get; set; }

    public int? YearClassStudentId { get; set; }

    public int? YearClassFeeId { get; set; }

    public decimal? Cencession { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
