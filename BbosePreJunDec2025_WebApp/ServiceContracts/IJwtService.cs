using BbosePreJunDec2025_WebApp.DTO;

namespace BbosePreJunDec2025_WebApp.ServiceContracts
{
    public interface IJwtService
    {
        AuthenticationResponse CreateJwtToken(ApplicationUser user);
    }
}
