using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class ExamGrade
{
    public int Id { get; set; }

    public string? GradName { get; set; }

    public int? GradLevel { get; set; }

    public decimal? WeightFrom { get; set; }

    public decimal? WeightTo { get; set; }

    public bool? Active { get; set; }

    public string? FinalResult { get; set; }
}
