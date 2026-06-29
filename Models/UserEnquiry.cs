using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class UserEnquiry
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public DateOnly? Dob { get; set; }

    public int? Gender { get; set; }

    public int? AddressEnquiryId { get; set; }

    public string? MobileNo1 { get; set; }

    public string? MobileNo2 { get; set; }

    public string? Email { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool? Active { get; set; }
}
