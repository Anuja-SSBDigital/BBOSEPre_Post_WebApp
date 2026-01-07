namespace BbosePreJunDec2025_WebApp.DTO
{
    public class ApplicationUser
    {
        public int? usedrid { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime? RefreshTokenExpirationDatetime { get; set; }
    }
}
