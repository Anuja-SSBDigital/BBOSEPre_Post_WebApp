using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class FlyReceived
{
    public string RollCode { get; set; } = null!;

    public string RollNumber { get; set; } = null!;

    public string SubjectCode { get; set; } = null!;

    public string? FlyBarcode { get; set; }

    public string? TopBarcode { get; set; }

    public string? BagNo { get; set; }

    public string? Remarks { get; set; }

    public DateTime? InsertedDate { get; set; }

    public string? FileName { get; set; }
}
