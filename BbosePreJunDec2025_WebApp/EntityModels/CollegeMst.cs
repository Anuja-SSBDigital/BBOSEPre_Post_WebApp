using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class CollegeMst
{
    public int PkCollegeId { get; set; }

    public string? StudyCenterCode { get; set; }

    public string? StudyCenterName { get; set; }

    public string? StudyCenterDistrict { get; set; }

    public string? StudyCenterBlock { get; set; }

    public bool? IsActive { get; set; }

    public string? Division { get; set; }

    public string? DivisionCode { get; set; }

    public virtual ICollection<StudentMst> StudentMsts { get; set; } = new List<StudentMst>();
}
