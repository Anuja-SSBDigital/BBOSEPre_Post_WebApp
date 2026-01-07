using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class PracticalAttendence
{
    public string Rollcode { get; set; } = null!;

    public string RollNumber { get; set; } = null!;

    public string? SubjectPaperCode { get; set; }

    public string? Absent { get; set; }

    public string? Remarks { get; set; }

    public string? Filename { get; set; }

    public DateTime? InsertedDate { get; set; }
}
