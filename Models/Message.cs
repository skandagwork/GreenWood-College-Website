using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Message
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string? UserMessage { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
