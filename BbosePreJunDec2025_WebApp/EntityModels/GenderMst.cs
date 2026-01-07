using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class GenderMst
{
    public int PkGenderId { get; set; }

    public string? GenderName { get; set; }

    public string? GenderAlias { get; set; }

    public virtual ICollection<StudentMst> StudentMsts { get; set; } = new List<StudentMst>();
}
