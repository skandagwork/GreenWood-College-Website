using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class OrgInfo
{
    public int Id { get; set; }

    public string? OrgName { get; set; }

    public string? OrgShortName { get; set; }

    public DateOnly? StartDate { get; set; }

    public int? AddressId { get; set; }

    public string? Phone1 { get; set; }

    public string? Phone2 { get; set; }

    public string? Email { get; set; }

    public string? Website { get; set; }

    public string? LogoPath { get; set; }

    public string? BannerPath { get; set; }

    public int? AppOrgInfoId { get; set; }

    public int? AppSchoolId { get; set; }
}
