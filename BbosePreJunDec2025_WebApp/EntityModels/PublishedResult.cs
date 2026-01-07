using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class PublishedResult
{
    public int PkResultPublishedId { get; set; }

    public string? Rollcode { get; set; }

    public string? RollNumber { get; set; }

    public string? RegistrationNumber { get; set; }

    public string? StudentFullname { get; set; }

    public string? FatherName { get; set; }

    public string? MotherName { get; set; }

    public string? PhotoPath { get; set; }

    public string? SignaturePath { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? StudyCenterCodeName { get; set; }

    public bool? IsPracticalPaper { get; set; }

    public string? SubjectCode { get; set; }

    public string? SubjectName { get; set; }

    public bool? IsOldMarks { get; set; }

    public string? TheoryMarks { get; set; }

    public string? PracticalMarks { get; set; }

    public string? TotalMarks { get; set; }

    public string? SubjectRemarks { get; set; }

    public string? GrandTotal { get; set; }

    public string? ResultRemarks { get; set; }

    public string? ImprovementRemarks { get; set; }

    public bool? IsBlocked { get; set; }

    public string? BlockedRemarks { get; set; }

    public DateOnly? ResultPublishedDate { get; set; }

    public bool? IsResultUpdate { get; set; }

    public string? ResultUpdateRemarks { get; set; }
}
