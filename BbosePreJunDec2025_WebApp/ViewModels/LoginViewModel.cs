using BbosePreJunDec2025_WebApp.EntityModels;
using System.ComponentModel.DataAnnotations;

namespace BbosePreJunDec2025_WebApp.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Username is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember Me")]
        public bool IsRememberMe { get; set; }
        public List<NotificationMst>notifications { get; set; } = new List<NotificationMst>();  

    }
}
