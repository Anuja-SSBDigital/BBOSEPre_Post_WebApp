using BbosePreJunDec2025_WebApp.ServiceContracts;
using BbosePreJunDec2025_WebApp.Services;
using BbosePreJunDec2025_WebApp.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Extensions;

namespace BbosePreJunDec2025_WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IDocumentDetails _documentDetails;
        private readonly IWebHostEnvironment _env;

        public AccountController(IAccountService accountService, IDocumentDetails documentDetails, IWebHostEnvironment env)
        {
            _accountService = accountService;
            _documentDetails = documentDetails;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var url = HttpContext.Request.GetEncodedUrl();

            // You can pass it to the view if needed
            ViewBag.CurrentUrl = url;
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
           var notifications= _documentDetails.GetActiveNotificationAsync().Result;
            LoginViewModel loginViewModel = new LoginViewModel
            {
                notifications = notifications
            };
            return View(loginViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(loginViewModel);
            }
            var response = await _accountService.ValidateUserAsync(loginViewModel);
            if (string.IsNullOrEmpty(response?.Token))
            {
                ModelState.AddModelError("", "Invalid username or password.");
                var notifications = _documentDetails.GetActiveNotificationAsync().Result;
                loginViewModel.notifications = notifications;
               
                return View(loginViewModel);
            }
            return RedirectToAction("Dashboard", "Home");
        }

        /// <summary>
        /// register new users
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(registerViewModel);
            }

            bool success = await _accountService.RegisterUserAsync(registerViewModel);

            if (!success)
            {
                ModelState.AddModelError("", "User already exists or registration failed.");
                return View(registerViewModel);
            }

            return RedirectToAction("Login", "Account");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

    }
}
