using BbosePreJunDec2025_WebApp.DTO;
using BbosePreJunDec2025_WebApp.EntityModels;
using BbosePreJunDec2025_WebApp.ViewModels;

namespace BbosePreJunDec2025_WebApp.ServiceContracts
{
    public interface IAccountService
    {
        Task<bool> RegisterUserAsync(RegisterViewModel model);
        Task<AuthenticationResponse> ValidateUserAsync(LoginViewModel model);
    }

}
