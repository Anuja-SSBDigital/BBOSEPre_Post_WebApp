using BbosePreJunDec2025_WebApp.DTO;
using BbosePreJunDec2025_WebApp.EntityModels;
using BbosePreJunDec2025_WebApp.ServiceContracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BbosePreJunDec2025_WebApp.Services
{
    public class StudentLoginService: IStudentLoginService
    {
        private readonly Bbose_PreDatabase _context;
        public readonly IJwtService _jwtService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public StudentLoginService(Bbose_PreDatabase context, IJwtService jwtService, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _jwtService = jwtService;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<CandidateLoginResult> ValidateCandidateAsync(string registrationNo, string dateOfBirthFormatted)
        {
            if (string.IsNullOrWhiteSpace(registrationNo) || string.IsNullOrWhiteSpace(dateOfBirthFormatted))
            {
                return new CandidateLoginResult
                {
                    IsValid = false,
                    Message = "Registration number and date of birth are required.",
                    RegistrationNo = null
                };
            }

            // Parse the DOB in DD-MM-YYYY format
            if (!DateTime.TryParseExact(dateOfBirthFormatted, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dob))
            {
                return new CandidateLoginResult
                {
                    IsValid = false,
                    Message = "Invalid date format. Please enter DOB in DD-MM-YYYY format.",
                    RegistrationNo = null
                };
            }

            // Find student from DB
            var student = await _context.StudentMsts
     .Include(s => s.FkCollege)
     .FirstOrDefaultAsync(s => s.RegistrationNumber == registrationNo && s.DateOfBirth == dob);

            if (student == null)
            {
                return new CandidateLoginResult
                {
                    IsValid = false,
                    Message = "Invalid registration number or date of birth.",
                    RegistrationNo = null
                };
            }
            var appUser = new ApplicationUser
            {
                usedrid = student.PkStudentId,
                UserName = student.StudentFullName,
                Email = student.EmailId
            };
            var authResponse = _jwtService.CreateJwtToken(appUser);

            // Step 6: Store claims in cookie
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, student.StudentFullName),
                 new Claim(ClaimTypes.Email, student.EmailId ?? ""), 
                new Claim("UserId", student.PkStudentId.ToString()),
                new Claim("CollegeCode", student.FkCollege.StudyCenterCode.ToString()),
                new Claim("CollegeName", student.FkCollege.StudyCenterName.ToString()),
                new Claim("RoleId", "3"),
                 new Claim("RegNo", student.RegistrationNumber.ToString()),
                new Claim("JWT", authResponse.Token)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProps = new AuthenticationProperties
            {
                IsPersistent = true, // if your LoginViewModel has this property
                ExpiresUtc = authResponse.RefreshTokenExpirationDatetime
            };

            var httpContext = _httpContextAccessor.HttpContext;
            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProps
            );




            return new CandidateLoginResult
            {
                IsValid = true,
                Message = "Login successful.",
                RegistrationNo = student.RegistrationNumber
            };
        }


    }
}
