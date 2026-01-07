namespace BbosePreJunDec2025_WebApp.ViewModels
{
    public class StudentDashBoardViewModel
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string RegistrationNo { get; set; }
        public string StudyCenterName { get; set; } = string.Empty;
        public string StudyCenterCode { get; set; } = string.Empty;
        public string PhotoBase64 { get; set; }
        public string SignBase64 { get; set; }
        public string PhotoFileName { get; set; }
        public string SignFileName { get; set; }
        public List<ActiveDocumentsLink> activeDocumentsLinks { get; set; } = new List<ActiveDocumentsLink>();

    }

}
