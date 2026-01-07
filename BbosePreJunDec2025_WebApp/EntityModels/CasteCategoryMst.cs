using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class CasteCategoryMst
{
    public int PkCasteCategoryId { get; set; }

    public string? CasteCategoryName { get; set; }

    public string? CastCategoryAlias { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<StudentMst> StudentMsts { get; set; } = new List<StudentMst>();
}
