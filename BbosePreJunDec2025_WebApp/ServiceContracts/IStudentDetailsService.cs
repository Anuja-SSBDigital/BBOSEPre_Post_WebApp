using BbosePreJunDec2025_WebApp.DTO;
using BbosePreJunDec2025_WebApp.EntityModels;
using BbosePreJunDec2025_WebApp.ViewModels;

namespace BbosePreJunDec2025_WebApp.ServiceContracts
{
    public interface IStudentDetailsService
    {
        Task<List<StudentBasicInfoDto>> GetStudentsByCollegeCodeAsync(string collegeCode);
        Task<StudentDetailsDto?> GetStudentDetailsByRegistrationNoAsync(string regNo);
        Task<(bool IsSuccess, string Message)> UpdateStudentAsync(StudentDetailsDto dto, IFormFile? photoFile, IFormFile? signFile);
        Task<StudentPreviewViewModel?> GetStudentPreviewAsync(string regNo);
        Task<List<CasteCategoryMst>> GetAllCasteCategoriesAsync();
        Task<List<GenderMst>> GetAllGendersAsync();
        Task<(string PhotoPath, string SignPath)> GetPhotoSignPath(string regno);
    }
}
