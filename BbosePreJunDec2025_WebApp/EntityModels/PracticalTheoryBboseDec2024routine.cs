using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class PracticalTheoryBboseDec2024routine
{
    public string? SubId { get; set; }

    public string? SubName { get; set; }

    public string? SubCode { get; set; }

    public string? SubType { get; set; }

    public DateOnly? Date { get; set; }

    public string? Day { get; set; }

    public string? Shift { get; set; }

    public string? Time { get; set; }
}
