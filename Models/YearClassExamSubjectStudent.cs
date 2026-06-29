using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassExamSubjectStudent
{
    public int Id { get; set; }

    public int? YearClassStudentId { get; set; }

    public int? YearClassExamSubjectId { get; set; }

    public string? Grade { get; set; }

    public decimal? Percentage { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public decimal? NoteBook { get; set; }

    public decimal? Sea { get; set; }

    public decimal? InternalMarksAttained { get; set; }

    public decimal? ExamMarksAttained { get; set; }

    public decimal? PresentDays { get; set; }

    public decimal? WorkingDays { get; set; }

    public string? Discipline { get; set; }

    public string? Remarks { get; set; }

    public bool? IsAbsent { get; set; }
}
