namespace BbosePreJunDec2025_WebApp.DTO
{
    public class AuthenticationResponse
    {
        public string? Person { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? Token { get; set; } = string.Empty;
        public string? RefreshToken { get; set; } = string.Empty;
        public DateTime expiration { get; set; }
        public DateTime RefreshTokenExpirationDatetime { get; set; }
    }
}
