using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class MarksProcessed
{
    public string? ExamType { get; set; }

    public string? AdmissionType { get; set; }

    public string? Rollcode { get; set; }

    public string? RollNumber { get; set; }

    public string? SubjectPaperCode { get; set; }

    public bool? IsPracticalpaper { get; set; }

    public bool? IsAbsentTheroy { get; set; }

    public bool? IsAbsentPractical { get; set; }

    public bool? IsExpelled { get; set; }

    public string? Fly { get; set; }

    public int? SubjectiveObtainedMarks { get; set; }

    public int? ObjectiveObtainedMarks { get; set; }

    public int? PracticalMarks { get; set; }

    public int? TheoryMarks { get; set; }

    public int? SubjectTotal { get; set; }

    public bool? IsOldMarks { get; set; }

    public int? OldTheoryMarks { get; set; }

    public int? OldPractical { get; set; }

    public int? OldSubjectTotal { get; set; }

    public bool? Isimproved { get; set; }

    public string? ImprovementRemarks { get; set; }

    public string? SubjectRemarks { get; set; }

    public int? GrandTotal { get; set; }

    public string? ResultRemarks { get; set; }
}
