using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class LoginUserSchool
{
    public int Id { get; set; }

    public int? LoginUserId { get; set; }

    public int? SchoolId { get; set; }

    public bool? Active { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public bool? IsDefault { get; set; }
}
