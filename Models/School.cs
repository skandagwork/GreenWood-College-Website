using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class School
{
    public int Id { get; set; }

    public string? SchoolCode { get; set; }

    public string? SchoolName { get; set; }

    public string? SchoolNameOtherLang { get; set; }

    public string? Description { get; set; }

    public string? LogoPath { get; set; }

    public int? AddressId { get; set; }

    public string? BannerPath { get; set; }

    public string? MobileNo1 { get; set; }

    public string? MobileNo2 { get; set; }

    public string? HeadSign1 { get; set; }

    public string? HeadSign2 { get; set; }

    public int? AppOrgInfoId { get; set; }

    public int? AppSchoolId { get; set; }

    public int? ActiveAcademicYearId { get; set; }

    public string? DiseCode { get; set; }

    public string? PayGatewayKeyId { get; set; }

    public string? PayGatewaySecrateCode { get; set; }

    public string? Medium { get; set; }
}
