using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class LinkMst
{
    public int PkLinkId { get; set; }

    public string? LinkName { get; set; }

    public string? LinkMessage { get; set; }

    public string? LinkPath { get; set; }

    public bool? IsActive { get; set; }

    public string? RoleName { get; set; }
}
