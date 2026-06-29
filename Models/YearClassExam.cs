using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassExam
{
    public int Id { get; set; }

    public int? YearClassId { get; set; }

    public int? ExamId { get; set; }

    public DateTime? ExamStart { get; set; }

    public DateTime? ExamEnd { get; set; }

    public bool? Published { get; set; }

    public string? ExamMessage { get; set; }

    public decimal? Weightage { get; set; }
}
