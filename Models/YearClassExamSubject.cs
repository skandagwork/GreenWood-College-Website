using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassExamSubject
{
    public int Id { get; set; }

    public int? YearClassExamId { get; set; }

    public int? YearClassSubjectId { get; set; }

    public DateTime? ExamStart { get; set; }

    public DateTime? ExamEnd { get; set; }

    public bool? Status { get; set; }

    public decimal? InternalMarks { get; set; }

    public decimal? NoteBookMaxMarks { get; set; }

    public decimal? SeaMaxMarks { get; set; }

    public decimal? ExamMarks { get; set; }

    public decimal? PassingMarks { get; set; }

    public decimal? Weightage { get; set; }

    public decimal? PresentDays { get; set; }

    public decimal? WorkingDays { get; set; }

    public string? Discipline { get; set; }
}
