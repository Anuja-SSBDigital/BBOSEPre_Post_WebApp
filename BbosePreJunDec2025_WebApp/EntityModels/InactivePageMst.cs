using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class InactivePageMst
{
    public int PkDisabledPageId { get; set; }

    public string? PageName { get; set; }

    public string? PageUrl { get; set; }

    public int? FkRoleId { get; set; }

    public bool? IsDisabled { get; set; }
}
