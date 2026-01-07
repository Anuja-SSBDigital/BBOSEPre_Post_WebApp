using BbosePreJunDec2025_WebApp.DTO;
using BbosePreJunDec2025_WebApp.EntityModels;
using BbosePreJunDec2025_WebApp.Models;
using BbosePreJunDec2025_WebApp.ServiceContracts;
using BbosePreJunDec2025_WebApp.Services;
using BbosePreJunDec2025_WebApp.ViewModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace BbosePreJunDec2025_WebApp.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IDocumentDetails _documentDetails;
        private readonly IStudentDetailsService _studentDetailsService;
       
        public HomeController(ILogger<HomeController> logger, IStudentDetailsService studentDetailsService, IDocumentDetails documentDetails)
        {
            _logger = logger;
            _studentDetailsService = studentDetailsService;
            _documentDetails = documentDetails;
           
        }
        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue("UserId");
            var CollegeCode = User.FindFirstValue("CollegeCode");
            var students = await _studentDetailsService.GetStudentsByCollegeCodeAsync(CollegeCode);
            var Links = await _documentDetails.GetActiveDocumentLinksAsync();
            DashBoardViewModel dashBoardViewModel = new DashBoardViewModel();
            dashBoardViewModel.studentBasicInfoDtos = students;
            dashBoardViewModel.activeDocumentsLinks = Links;
            dashBoardViewModel.activeDocumentsLinks.RemoveAll(x => x.RoleName == "Student");
            dashBoardViewModel.CollegeCode = CollegeCode;
            dashBoardViewModel.CollegeName = User.FindFirstValue("CollegeName");


            return View(dashBoardViewModel);
        }
        public async Task<IActionResult> Edit(string regNo)
        {
            var student = await _studentDetailsService.GetStudentDetailsByRegistrationNoAsync(regNo);

            var genders = await _studentDetailsService.GetAllGendersAsync();
            var castes = await _studentDetailsService.GetAllCasteCategoriesAsync();

            ViewBag.Genders = new SelectList(genders, "PkGenderId", "GenderName", student?.FkGenderId);
            ViewBag.CasteCategories = new SelectList(castes, "PkCasteCategoryId", "CasteCategoryName", student?.FkCasteCategoryId);

            return View(student); 
        }
        [HttpPost]
        public async Task<IActionResult> Edit(StudentDetailsDto studentDetailsDto, IFormFile PhotoUpload, IFormFile SignatureUpload)
        {
            var (isSuccess, message) = await _studentDetailsService.UpdateStudentAsync(studentDetailsDto, PhotoUpload, SignatureUpload);

            if (isSuccess)
            {
                TempData["SuccessMessage"] = message; // optional
                return RedirectToAction("Dashboard");
            }
            var genders = await _studentDetailsService.GetAllGendersAsync();
            var castes = await _studentDetailsService.GetAllCasteCategoriesAsync();

            ViewBag.Genders = new SelectList(genders, "PkGenderId", "GenderName", studentDetailsDto?.FkGenderId);
            ViewBag.CasteCategories = new SelectList(castes, "PkCasteCategoryId", "CasteCategoryName", studentDetailsDto?.FkCasteCategoryId);
            var (photoPath, signPath) = await _studentDetailsService.GetPhotoSignPath(studentDetailsDto.RegistrationNumber);
            studentDetailsDto.PhotoFileName = photoPath;
            studentDetailsDto.SignFileName = signPath;
            ModelState.AddModelError(string.Empty, message); // show error from service
            return View(studentDetailsDto);
        }



        public async Task<IActionResult> Preview(string regNo)
        {
            if (string.IsNullOrEmpty(regNo))
                return BadRequest("Registration number is required.");

            var viewModel = await _studentDetailsService.GetStudentPreviewAsync(regNo);

            if (viewModel == null)
                return NotFound("Student not found.");

            return PartialView("_StudentPreview", viewModel);
        }
        public async Task<IActionResult> DummyDownload(string regNo)
        {
            var model = await _documentDetails.GetStudentDocumentDetailsAsync(regNo);

            if (model == null)
                return NotFound();
            await _documentDetails.UpdateCollegeDownloadAsync(regNo,"Dummy");
            return View(model);
        }
        /// <summary>
        /// To download practical admit card
        /// </summary>
        /// <param name="regNo"></param>
        /// <returns></returns>
        public async Task<IActionResult> PracticalAdmitcard(string regNo)
        {
            var model = await _documentDetails.GetStudentDocumentDetailsPracticalAsync(regNo);
            if (model == null)
                return NotFound();
            await _documentDetails.UpdateCollegeDownloadAsync(regNo, "Practical");
            return View(model);
        }
        /// <summary>
        /// To download Theory admit card
        /// </summary>
        /// <param name="regNo"></param>
        /// <returns></returns>
        public async Task<IActionResult> TheoryAdmitcard(string regNo)
        {
            var model = await _documentDetails.GetStudentDocumentDetailsTheoryAsync(regNo);
            if (model == null)
                return NotFound();
            await _documentDetails.UpdateCollegeDownloadAsync(regNo, "Theory");
            return View(model);
        }

        public async Task<IActionResult> AllDummyAdmitCard()
        {
            var CollegeCode = User.FindFirstValue("CollegeCode");
            var model = await _documentDetails.GetAllStudentDocumentDetailsAsync(CollegeCode);
            if (model == null)
                return NotFound();
            await _documentDetails.UpdateCollegeDownloadForAllAsync(CollegeCode, "Dummy");
            return View(model);
            //return PartialView("_AllDummyAdmitCardsPartial", model);

        }

        public async Task<IActionResult> DownloadSelectedDummy(string regNos)
        {
            if (string.IsNullOrWhiteSpace(regNos))
                return BadRequest("No registration numbers provided.");

            var regNoList = regNos.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                  .Select(r => r.Trim())
                                  .ToList();

            if (!regNoList.Any())
                return BadRequest("Invalid registration numbers.");

            // ✅ Create a list to store all models
            List<BbosePreJunDec2025_WebApp.ViewModels.AdmitCardViewModel> allModels =
                new List<BbosePreJunDec2025_WebApp.ViewModels.AdmitCardViewModel>();

            foreach (var regNo in regNoList)
            {
                var model = await _documentDetails.GetStudentDocumentDetailsAsync(regNo);
                if (model == null)
                    continue; // skip missing ones

                // Update download status
                await _documentDetails.UpdateCollegeDownloadAsync(regNo, "Dummy");

                // ✅ Add to list
                allModels.Add(model);
            }

            if (!allModels.Any())
                return NotFound("No valid student records found.");

            // ✅ Now you can return the list to a View, PartialView, or process further
            // Example: return a view that displays all selected Dummy Admit Cards
            return View(allModels);
        }


        public async Task<IActionResult> DownloadSelectedTheory(string regNos)
        {
            if (string.IsNullOrWhiteSpace(regNos))
                return BadRequest("No registration numbers provided.");

            var regNoList = regNos.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                  .Select(r => r.Trim())
                                  .ToList();

            if (!regNoList.Any())
                return BadRequest("Invalid registration numbers.");

            // ✅ Create a list to store all models
            List<BbosePreJunDec2025_WebApp.ViewModels.AdmitCardViewModel> allModels =
                new List<BbosePreJunDec2025_WebApp.ViewModels.AdmitCardViewModel>();

            foreach (var regNo in regNoList)
            {
                var model = await _documentDetails.GetStudentDocumentDetailsTheoryAsync(regNo);
                if (model == null)
                    continue; // skip missing ones

                // Update download status
                await _documentDetails.UpdateCollegeDownloadAsync(regNo, "Theory");

                // ✅ Add to list
                allModels.Add(model);
            }

            if (!allModels.Any())
                return NotFound("No valid student records found.");

            // ✅ Now you can return the list to a View, PartialView, or process further
            // Example: return a view that displays all selected Dummy Admit Cards
            return View(allModels);
        }

        public async Task<IActionResult> DownloadSelectedPractical(string regNos)
        {
            if (string.IsNullOrWhiteSpace(regNos))
                return BadRequest("No registration numbers provided.");

            var regNoList = regNos.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                  .Select(r => r.Trim())
                                  .ToList();

            if (!regNoList.Any())
                return BadRequest("Invalid registration numbers.");

            // ✅ Create a list to store all models
            List<BbosePreJunDec2025_WebApp.ViewModels.AdmitCardViewModel> allModels =
                new List<BbosePreJunDec2025_WebApp.ViewModels.AdmitCardViewModel>();

            foreach (var regNo in regNoList)
            {
                var model = await _documentDetails.GetStudentDocumentDetailsPracticalAsync(regNo);
                if (model == null)
                    continue; // skip missing ones

                // Update download status
                await _documentDetails.UpdateCollegeDownloadAsync(regNo, "Practical");


                // ✅ Add to list
                if ((model.MainSubjects != null && model.MainSubjects.Any()) ||
                   (model.AdditionalSubjects != null && model.AdditionalSubjects.Any()))
                {
                    allModels.Add(model);
                }


               
            }

            if (!allModels.Any())
                return NotFound("No valid student records found.");

            // ✅ Now you can return the list to a View, PartialView, or process further
            // Example: return a view that displays all selected Dummy Admit Cards
            return View(allModels);
        }


        /// <summary>
        /// all theory admit card
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> AllTheoryAdmitCard()
        {
            var CollegeCode = User.FindFirstValue("CollegeCode");
            var model = await _documentDetails.GetAllStudentDocumentDetailsTheoryAsync(CollegeCode);
            if (model == null)
                return NotFound();
            await _documentDetails.UpdateCollegeDownloadForAllAsync(CollegeCode, "Theory");
            return View(model);
            //return PartialView("_AllDummyAdmitCardsPartial", model);

        }
        public async Task<IActionResult> AllPracticalAdmitCard()
        {
            var CollegeCode = User.FindFirstValue("CollegeCode");
            var model = await _documentDetails.GetAllStudentDocumentDetailsPracticalAsync(CollegeCode);
            if (model == null)
                return NotFound();
            await _documentDetails.UpdateCollegeDownloadForAllAsync(CollegeCode, "Practical");
            return View(model);
            //return PartialView("_AllDummyAdmitCardsPartial", model);

        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
