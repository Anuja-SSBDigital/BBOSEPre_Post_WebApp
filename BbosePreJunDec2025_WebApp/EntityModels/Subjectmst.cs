using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class Subjectmst
{
    public string? PkSubjectPaperId { get; set; }

    public int? SubjectPaperCode { get; set; }

    public string? SubjectPaperName { get; set; }

    public string? IsPracticalPaper { get; set; }

    public DateTime? TheoryExamDate { get; set; }

    public string? TheoryExamDay { get; set; }

    public string? TheoryExamTime { get; set; }

    public string? TheoryExamShift { get; set; }

    public string? PracticalExamDate { get; set; }

    public string? PracticalExamDay { get; set; }

    public string? PracticalExamTime { get; set; }

    public string? PracticalExamShift { get; set; }
}
