using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class PracticalAttendenceReceived
{
    public string? Rollcode { get; set; }

    public string? RollNumber { get; set; }

    public string SubjectCode { get; set; } = null!;

    public string? AbsentRemarks { get; set; }

    public string? ExceptionRemarks { get; set; }

    public string? Remarks { get; set; }

    public string? FileName { get; set; }

    public DateTime? InsertedDate { get; set; }
}
