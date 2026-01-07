using BbosePreJunDec2025_WebApp.DTO;

namespace BbosePreJunDec2025_WebApp.ViewModels
{
    public class DashBoardViewModel
    {
        public string? CollegeCode { get; set; }
        public string? CollegeName { get; set; }
        public List<StudentBasicInfoDto> studentBasicInfoDtos { get; set; } = new List<StudentBasicInfoDto>();
        public List<ActiveDocumentsLink> activeDocumentsLinks { get; set; } = new List<ActiveDocumentsLink>();
    }

    public class ActiveDocumentsLink
    {

        public string? DocumentUrl { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentMessage { get; set; }
        public string RoleName { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
