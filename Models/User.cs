using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class User
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public DateOnly? Dob { get; set; }

    public int? Gender { get; set; }

    public int? AddressId { get; set; }

    public string? MobileNo1 { get; set; }

    public string? MobileNo2 { get; set; }

    public string? Email { get; set; }

    public bool? Active { get; set; }

    public int? HistoryId { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public string? FormattedAddress { get; set; }

    public string? FormattedAddress1 { get; set; }

    public int? PermAddressId { get; set; }

    public int? TempAddressId { get; set; }

    public string? AadhaarNo { get; set; }

    public string? PanNumber { get; set; }

    public string? Email2 { get; set; }

    public string? BioMaxId { get; set; }

    public int? BloodGroup { get; set; }

    public int? MobilePin { get; set; }

    public int? BioMaxPush { get; set; }
}
