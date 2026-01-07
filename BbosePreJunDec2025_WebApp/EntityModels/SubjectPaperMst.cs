using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class SubjectPaperMst
{
    public int PkSubjectPaperId { get; set; }

    public string? SubjectPaperCode { get; set; }

    public string? SubjectPaperName { get; set; }

    public bool? IsPracticalPaper { get; set; }

    public DateOnly? TheoryExamDate { get; set; }

    public string? TheoryExamDay { get; set; }

    public string? TheoryExamTime { get; set; }

    public string? TheoryExamShift { get; set; }

    public DateOnly? PracticalExamDate { get; set; }

    public string? PracticalExamDay { get; set; }

    public string? PracticalExamTime { get; set; }

    public string? PracticalExamShift { get; set; }

    public virtual ICollection<StudentSubjectAppliedMst> StudentSubjectAppliedMsts { get; set; } = new List<StudentSubjectAppliedMst>();
}
