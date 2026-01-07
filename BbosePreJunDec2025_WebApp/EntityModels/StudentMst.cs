using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class StudentMst
{
    public int PkStudentId { get; set; }

    public string? RegistrationNumber { get; set; }

    public string? EnrollnmentNo { get; set; }

    public string? StudentFullName { get; set; }

    public string? FatherName { get; set; }

    public string? MotherName { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public int? FkCollegeId { get; set; }

    public int? FkCasteCategoryId { get; set; }

    public int? FkGenderId { get; set; }

    public int? FkExamTypeId { get; set; }

    public string? AdmissionType { get; set; }

    public string? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? PhotoPath { get; set; }

    public string? SignaturePath { get; set; }

    public string? Address { get; set; }

    public string? PinCode { get; set; }

    public string? RollNumber { get; set; }

    public string? TheoryCenterCode { get; set; }

    public string? TheoryCenterName { get; set; }

    public string? PracticalCenterCode { get; set; }

    public string? PracticalCenterName { get; set; }

    public bool? IsBlocked { get; set; }

    public string? BlockedRemarks { get; set; }

    public string? UpdatedField { get; set; }

    public string? AadharNumber { get; set; }

    public bool? IsStudentDummyDownload { get; set; }

    public bool? IsStudentTheoryDownload { get; set; }

    public bool? IsStudentPracticaldownload { get; set; }

    public bool? IsCollegeDummyDownload { get; set; }

    public bool? IsCollegeTheoryDownload { get; set; }

    public bool? IsCollegePracticaldownload { get; set; }

    public string? ExamSession { get; set; }

    public virtual CasteCategoryMst? FkCasteCategory { get; set; }

    public virtual CollegeMst? FkCollege { get; set; }

    public virtual ExamTypeMst? FkExamType { get; set; }

    public virtual GenderMst? FkGender { get; set; }

    public virtual ICollection<StudentSubjectAppliedMst> StudentSubjectAppliedMsts { get; set; } = new List<StudentSubjectAppliedMst>();
}
