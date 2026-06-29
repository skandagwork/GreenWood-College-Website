using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class AddressEnquiry
{
    public int Id { get; set; }

    public string? HouseNo { get; set; }

    public string? StreetName { get; set; }

    public string? LocationOrVillage { get; set; }

    public string? Hobli { get; set; }

    public string? SubDistOrTq { get; set; }

    public string? District { get; set; }

    public string? State { get; set; }

    public string? PinCode { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
