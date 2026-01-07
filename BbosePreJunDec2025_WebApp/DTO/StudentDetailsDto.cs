using System.ComponentModel.DataAnnotations;

namespace BbosePreJunDec2025_WebApp.DTO
{
    public class StudentDetailsDto
    {
        public int PkStudentId { get; set; }
        [Display(Name = "Registration Number")]
        public string? RegistrationNumber { get; set; }
        [Display(Name = "Student Full Name")]
        public string? StudentFullName { get; set; }
        [Display(Name = "Father Name")]
        public string? FatherName { get; set; }
        [Display(Name = "Mother Name")]
        public string? MotherName { get; set; }
        [Display(Name = "Date Of Birth")]
        public DateTime? DateOfBirth { get; set; }
        [Display(Name = "Gender Name")]
        public string? GenderName { get; set; }
        public int? FkGenderId { get; set; }
        [Display(Name = "Caste Category Name")]
        public string? CasteCategoryName { get; set; }
        public int? FkCasteCategoryId { get; set; }
        [Display(Name = "Mobile No.")]
        public string? MobileNo { get; set; }
        [Display(Name = "Email Id")]
        public string? EmailId { get; set; }
        public string? Address { get; set; }
        public string? Photopath { get; set; }
        public string? SignaturePath { get; set; }
        public string? Imagebase64 { get; set; }
        public string? Signbase64 { get; set; }
        public  string CollegeName { get; set; }
        public string CollegeCode { get; set; }
        public string? PhotoFileName { get; set; }
        public string? SignFileName { get; set; }

    }
}
