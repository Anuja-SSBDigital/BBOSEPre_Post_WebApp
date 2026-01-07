using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class PracticalDetail
{
    public string? Rollcode { get; set; }

    public string? RollNumber { get; set; }

    public string? SubjectPaperCode { get; set; }

    public int? ObtainedMarks { get; set; }

    public string? TopBarcode { get; set; }

    public string? Remarks { get; set; }

    public string? Filename { get; set; }

    public DateTime? InsertedDate { get; set; }
}
