using BbosePreJunDec2025_WebApp.EntityModels;
using BbosePreJunDec2025_WebApp.ServiceContracts;
using BbosePreJunDec2025_WebApp.Services;
using BbosePreJunDec2025_WebApp.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.RegularExpressions;


namespace BbosePreJunDec2025_WebApp.Controllers
{
 
    public class StudentController : Controller
    {
        private readonly IStudentLoginService _StudentLoginService;
        private readonly IDocumentDetails _documentDetails;
        private readonly IStudentDetailsService _studentDetailsService;
        public StudentController(IStudentLoginService studentLoginService, IStudentDetailsService studentDetailsService, IDocumentDetails documentDetails)
        {
            _StudentLoginService= studentLoginService;
            _studentDetailsService = studentDetailsService;
            _documentDetails = documentDetails;
        }

        [HttpGet]
        public IActionResult CandidateLogin()
        {
            var notifications = _documentDetails.GetActiveNotificationAsync().Result;
            CandidateLoginViewModel candidateLoginViewModel = new CandidateLoginViewModel
            {
                notifications = notifications
            };
            return View(candidateLoginViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> CandidateLogin(CandidateLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _StudentLoginService.ValidateCandidateAsync(model.RegistrationNo, model.DateOfBirth);

            if (result.IsValid)
            {
                return RedirectToAction("StudentDashboard", new { regNo = result.RegistrationNo });
            }

            return View(model);
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> StudentDashboard(string  regNo)
        {
            var student = await _studentDetailsService.GetStudentDetailsByRegistrationNoAsync(regNo);
            var Links = await _documentDetails.GetActiveDocumentLinksAsync();
            StudentDashBoardViewModel studentDashBoardViewModel = new StudentDashBoardViewModel();
            studentDashBoardViewModel.Id = student.PkStudentId;
            studentDashBoardViewModel.StudentName = student.StudentFullName;
            studentDashBoardViewModel.RegistrationNo = student.RegistrationNumber;
            studentDashBoardViewModel.StudyCenterName = student.CollegeName;
            studentDashBoardViewModel.StudyCenterCode = student.CollegeCode;
            studentDashBoardViewModel.PhotoBase64 = student.Imagebase64;
            studentDashBoardViewModel.SignBase64 = student.Signbase64;
            studentDashBoardViewModel.PhotoFileName = student.PhotoFileName;
            studentDashBoardViewModel.SignFileName = student.SignFileName;
            studentDashBoardViewModel.activeDocumentsLinks = Links;
            studentDashBoardViewModel.activeDocumentsLinks.RemoveAll(x => x.RoleName == "College");
            return View(studentDashBoardViewModel);
        }
        public async Task<IActionResult> DummyAdmitCard(string regNo)
        {
            var model = await _documentDetails.GetStudentDocumentDetailsAsync(regNo);

            if (model == null)
                return NotFound();
            await _documentDetails.UpdateStudentDownloadAsync(regNo, "Dummy");
            return View(model);
        }
        public async Task<IActionResult> TheoryAdmitCard()
        {
            var regNo = User.FindFirstValue("RegNo");

            if (string.IsNullOrWhiteSpace(regNo))
            {
                return RedirectToAction("CandidateLogin", "Student");
            }


            var model = await _documentDetails.GetStudentDocumentDetailsTheoryAsync(regNo);

            if (model == null)
                return NotFound();
            await _documentDetails.UpdateStudentDownloadAsync(regNo, "Theory");
            return View(model);
        }
        public async Task<IActionResult> PracticalAdmitCard()
        {
            var regNo = User.FindFirstValue("RegNo");

            if (string.IsNullOrWhiteSpace(regNo))
            {
                return RedirectToAction("CandidateLogin", "Student");
            }


            var model = await _documentDetails.GetStudentDocumentDetailsPracticalAsync(regNo);

            if (model == null)
                return NotFound();
            await _documentDetails.UpdateStudentDownloadAsync(regNo, "Practical");
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }




    }
}
