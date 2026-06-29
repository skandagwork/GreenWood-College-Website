using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class MessageTemplate
{
    public int Id { get; set; }

    public string? TemplateName { get; set; }

    public string? TemplateFormat { get; set; }

    public int? Var1Length { get; set; }

    public int? Var2Length { get; set; }

    public int? Var3Length { get; set; }
}
