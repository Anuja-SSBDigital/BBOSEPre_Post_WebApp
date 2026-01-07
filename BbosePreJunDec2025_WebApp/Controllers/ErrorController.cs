using Microsoft.AspNetCore.Mvc;

namespace BbosePreJunDec2025_WebApp.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Exception(string msg)
        {
            //ViewBag.Message = HttpContext.Items["AccessDeniedMessage"]?.ToString()
            //          ?? "An unexpected error occurred.";
            //return View();
            if (msg == "accessdenied")
                ViewBag.Message = "You do not have rights to access this page.";
            else
                ViewBag.Message = "An unexpected error occurred.";

            return View();
        }
    }
}
