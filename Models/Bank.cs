using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class Bank
{
    public int Id { get; set; }

    public string? BankName { get; set; }

    public string? AccountNo { get; set; }

    public string? IfscCode { get; set; }

    public string? Branch { get; set; }

    public string? BankAddress { get; set; }
}
