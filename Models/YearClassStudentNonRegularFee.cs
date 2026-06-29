using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassStudentNonRegularFee
{
    public int Id { get; set; }

    public int? YearClassStudentId { get; set; }

    public int? YearClassFeeId { get; set; }
}
