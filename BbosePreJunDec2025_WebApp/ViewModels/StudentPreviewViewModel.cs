using System.ComponentModel.DataAnnotations;

namespace BbosePreJunDec2025_WebApp.ViewModels
{
    public class StudentPreviewViewModel
    {
        [Display(Name = "Registration No")]
        public string RegistrationNumber { get; set; }

        [Display(Name = "Student Name")]
        public string StudentFullName { get; set; }

        [Display(Name = "Father's Name")]
        public string FatherName { get; set; }

        [Display(Name = "Mother's Name")]
        public string MotherName { get; set; }

        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Gender")]
        public string GenderName { get; set; }

        [Display(Name = "Caste Category")]
        public string CasteCategoryName { get; set; }

        [Display(Name = "College Name")]
        public string CollegeName { get; set; }

        [Display(Name = "Exam Type")]
        public string ExamType { get; set; }

        [Display(Name = "Admission Type")]
        public string AdmissionType { get; set; }

        [Display(Name = "Mobile Number")]
        public string MobileNo { get; set; }

        [Display(Name = "Email Address")]
        public string EmailId { get; set; }

        [Display(Name = "Address")]
        public string Address { get; set; }

        [Display(Name = "Postal Code")]
        public string PinCode { get; set; }

        [Display(Name = "Photo")]
        public string PhotoBase64 { get; set; }

        [Display(Name = "Signature")]
        public string SignBase64 { get; set; }
        public string? PhotoPath { get; set; }
        public string? SignaturePath { get; set; }

        [Display(Name = "Subjects")]
        public List<SubjectDto> Subjects { get; set; } = new();
    }

    public class SubjectDto
    {
        [Display(Name = "Subject Name")]
        public string SubjectName { get; set; }

        [Display(Name = "Subject Code")]
        public string SubjectCode { get; set; }
    }

}
