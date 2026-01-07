using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class SubjectiveonlineMarksReceived
{
    public string? FlyBarcode { get; set; }

    public string? BagNo { get; set; }

    public string? TopBarcode { get; set; }

    public string SubjectCode { get; set; } = null!;

    public int? FoilObtainedMarks { get; set; }

    public int? AwardObtainedMarks { get; set; }

    public int? OnlineObtainedMarks { get; set; }

    public int? FinalMarks { get; set; }

    public string? ExceptionRemarks { get; set; }

    public string? Remarks { get; set; }

    public string? AwardFileName { get; set; }

    public string? FoilFileName { get; set; }

    public string? OnlineFilename { get; set; }

    public DateTime? InsertedDate { get; set; }
}
