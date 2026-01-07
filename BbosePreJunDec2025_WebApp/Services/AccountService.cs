using BbosePreJunDec2025_WebApp.DTO;
using BbosePreJunDec2025_WebApp.EntityModels;
using BbosePreJunDec2025_WebApp.ServiceContracts;
using BbosePreJunDec2025_WebApp.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BbosePreJunDec2025_WebApp.Services
{
    public class AccountService: IAccountService
    {
        public readonly Bbose_PreDatabase _context;
        public readonly IJwtService _jwtService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AccountService(Bbose_PreDatabase context,IJwtService jwtService, IHttpContextAccessor httpContextAccessor)
        {
            
            _context = context;
            _jwtService = jwtService;
            _httpContextAccessor = httpContextAccessor;
        }
        /// <summary>
        /// Function to Register user .
        /// Returns true for success insert and false if user exists
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> RegisterUserAsync(RegisterViewModel model)
        {
            bool userExists = _context.UserMsts.Any(u => u.FullName == model.UserName || u.Email == model.Email);

            var user = new UserMst
            {
                FullName = model.UserName,
                Email = model.Email,
                CollegeCode = model.CollegeCode,
                PlainTextPassword = model.Password ,
                PasswordHash= HashPassword(model.Password),
                Salt= "BBOSE",
                CreatedAt= DateTime.Now
            };
            _context.UserMsts.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }

       public async Task<AuthenticationResponse> ValidateUserAsync(LoginViewModel model)
        {
            // Step 1: Fetch the user by email or full name
            var user = await _context.UserMsts
                .FirstOrDefaultAsync(u => u.Email == model.UserName || u.FullName == model.UserName);

            if (user == null)
                return null;

            // Step 2: Recompute password hash using stored salt
            string hashedInputPassword = HashPasswordWithSalt(model.Password, user.Salt);

            // Step 3: Compare stored and input hashes
            if (user.PasswordHash == hashedInputPassword)
            {
                // Step 4: Create user object to include in token
                var appUser = new ApplicationUser
                {
                    usedrid = user.UserId,
                    UserName = user.FullName,
                    Email = user.Email
                };

                // Step 5: Generate JWT token
                var authResponse = _jwtService.CreateJwtToken(appUser);

                // Step 6: Store claims in cookie
                var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("UserId", user.UserId.ToString()),
                new Claim("CollegeCode", user.CollegeCode.ToString()),
                new Claim("CollegeName", user.CollegeName.ToString()),
                new Claim("RoleId", user.FkRoleId.ToString()),
                new Claim("JWT", authResponse.Token)
            };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var authProps = new AuthenticationProperties
                {
                    IsPersistent = model.IsRememberMe, // if your LoginViewModel has this property
                    ExpiresUtc = authResponse.RefreshTokenExpirationDatetime
                };      

                var httpContext = _httpContextAccessor.HttpContext;
                await httpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProps
                );

                return authResponse;
            }
            return null; // Invalid password
        }
        private string HashPassword(string password)
        {
            // Combine password with salt
            string saltedPassword = "BBOSE" + password;

            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(saltedPassword);
                byte[] hashBytes = sha256.ComputeHash(bytes);

                // Convert to hex string
                var builder = new StringBuilder();
                foreach (var b in hashBytes)
                    builder.Append(b.ToString("x2"));

                return builder.ToString();
            }
        }
        private string HashPasswordWithSalt(string password, string salt)
        {
            string saltedPassword = salt + password;

            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(saltedPassword);
                byte[] hashBytes = sha256.ComputeHash(bytes);

                return Convert.ToHexString(hashBytes).ToLower(); // consistent with storage
            }
        }







    }
}
