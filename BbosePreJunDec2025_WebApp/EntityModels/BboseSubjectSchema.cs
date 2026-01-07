using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class BboseSubjectSchema
{
    public string? SlNo { get; set; }

    public string? SubName { get; set; }

    public string? SubCode { get; set; }

    public string? SubType { get; set; }

    public string? FullMarks { get; set; }

    public string? PracticalFullMarks { get; set; }

    public int? SubjectiveMarks { get; set; }

    public int? ObjectiveMarks { get; set; }

    public int? TheoryPassMarks { get; set; }

    public int? PracticalPassMarks { get; set; }
}
