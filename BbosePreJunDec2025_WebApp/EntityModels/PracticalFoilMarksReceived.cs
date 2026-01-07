using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class PracticalFoilMarksReceived
{
    public string RollCode { get; set; } = null!;

    public string RollNumber { get; set; } = null!;

    public string SubjectCode { get; set; } = null!;

    public int? FoilObtainedMarks { get; set; }

    public int? AwardObtainedMarks { get; set; }

    public int? FinalMarks { get; set; }

    public string? ExceptionRemarks { get; set; }

    public string? Remarks { get; set; }

    public string? AwardFileName { get; set; }

    public string? FoilFileName { get; set; }

    public DateTime? InsertedDate { get; set; }
}
