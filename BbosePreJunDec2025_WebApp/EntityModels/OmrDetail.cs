using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class OmrDetail
{
    public string? Rollcode { get; set; }

    public string? RollNumber { get; set; }

    public string? SubjectPaperCode { get; set; }

    public int? ObtainedMarks { get; set; }

    public string? OmrBarcode { get; set; }

    public string? Remarks { get; set; }

    public string? FileName { get; set; }

    public DateTime? InsertedDate { get; set; }
}
