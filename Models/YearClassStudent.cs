using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class YearClassStudent
{
    public int Id { get; set; }

    public int? YearClassId { get; set; }

    public int? StudentId { get; set; }

    public int? RollNo { get; set; }

    public int? HostelRoomId { get; set; }

    public int? StopId { get; set; }

    public int? StatusId { get; set; }

    public int? HouseId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? Combination { get; set; }

    public int? StageId { get; set; }

    public int? DropStopId { get; set; }

    public string? ExamRollNumber { get; set; }
}
