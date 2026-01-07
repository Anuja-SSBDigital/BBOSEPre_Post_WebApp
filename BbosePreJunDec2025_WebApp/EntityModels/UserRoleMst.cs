using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class UserRoleMst
{
    public int PkRoleId { get; set; }

    public string? RoleName { get; set; }

    public string? RoleAlias { get; set; }

    public bool? IsActive { get; set; }
}
