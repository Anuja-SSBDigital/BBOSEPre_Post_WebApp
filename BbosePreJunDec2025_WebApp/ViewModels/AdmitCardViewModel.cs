namespace BbosePreJunDec2025_WebApp.ViewModels
{
    public class AdmitCardViewModel
    {
        public string ExamRollNo { get; set; }
        public string RegistrationNo { get; set; }
        public string CandidateName { get; set; }
        public string FatherOrHusbandName { get; set; }
        public string MotherName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string AadharNo { get; set; }
        public string Category { get; set; }
        public string Gender { get; set; }
        public string? PhotoBase64 { get; set; }
        public string? SignBase64 { get; set; }
        public string? PhotoFileName { get; set; }
        public string? SignFileName { get; set; }

        public string StudyCenterCode { get; set; }
        public string StudyCenterName { get; set; }

        public string ExamCenterCode { get; set; }
        public string ExamCenterName { get; set; }
        public string ExamSession { get; set; }

        public List<SubjectDetail> MainSubjects { get; set; }
        public List<SubjectDetail> AdditionalSubjects { get; set; }
    }
    public class SubjectDetail
    {
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }
        public DateTime? ExamDate { get; set; }
        public string Examday { get; set; }
        public string ExamTime { get; set; }
        public string Examshift { get; set; }    
    }
}
