using BbosePreJunDec2025_WebApp.DTO;

namespace BbosePreJunDec2025_WebApp.ServiceContracts
{
    public interface IStudentLoginService
    {
        Task<CandidateLoginResult> ValidateCandidateAsync(string registrationNo, string dateOfBirthFormatted);
    }
}
