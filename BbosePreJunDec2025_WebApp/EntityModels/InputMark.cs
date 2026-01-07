using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class InputMark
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
}
