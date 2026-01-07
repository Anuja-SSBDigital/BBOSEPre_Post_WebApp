using BbosePreJunDec2025_WebApp.EntityModels;
using System.ComponentModel.DataAnnotations;

namespace BbosePreJunDec2025_WebApp.ViewModels
{
    public class CandidateLoginViewModel
    {
        [Required(ErrorMessage = "Registration No is required")]
        public string RegistrationNo { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        public string DateOfBirth { get; set; }
        public List<NotificationMst> notifications { get; set; } = new List<NotificationMst>();
    }
}
