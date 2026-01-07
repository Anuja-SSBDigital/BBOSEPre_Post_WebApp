namespace BbosePreJunDec2025_WebApp.DTO
{
    public class CandidateLoginResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public string? RegistrationNo { get; set; } // Null if not valid
    }
}
