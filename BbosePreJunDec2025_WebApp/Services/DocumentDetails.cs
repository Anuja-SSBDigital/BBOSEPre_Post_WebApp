using BbosePreJunDec2025_WebApp.EntityModels;
using BbosePreJunDec2025_WebApp.ServiceContracts;
using BbosePreJunDec2025_WebApp.ViewModels;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace BbosePreJunDec2025_WebApp.Services
{
    public class DocumentDetails: IDocumentDetails
    {
        public readonly Bbose_PreDatabase _context;
        private readonly IImageService _ImageService;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        public DocumentDetails(Bbose_PreDatabase context, IImageService imageService, IConfiguration configuration, IWebHostEnvironment env)
        {
            _context = context;
            _ImageService = imageService;
            _configuration = configuration;
            _env = env;
        }
        public string GetPhotoPhysicalPath(string relativePath)
        {
            return Path.Combine(_env.WebRootPath, "images", "photos", relativePath);
        }

        public async Task<AdmitCardViewModel?> GetStudentDocumentDetailsAsync(string regNo)
        {
            var student = await _context.StudentMsts
                .Include(s => s.FkCollege)
                .Include(s => s.FkCasteCategory)
                .Include(s => s.FkGender)
                .Include(s => s.FkExamType)
                .Include(s => s.StudentSubjectAppliedMsts)
                    .ThenInclude(ss => ss.FkSubjectPaper)
                .FirstOrDefaultAsync(s => s.RegistrationNumber == regNo);

            if (student == null) return null;

           // string photopath = GetPhotoPhysicalPath(student.PhotoPath.TrimStart('/'));

        string baseUrlPhoto = _configuration["ImageBaseUrlPhoto"] ?? "";
            string photoUrl = !string.IsNullOrEmpty(student.PhotoPath)
               ? $"{baseUrlPhoto.TrimEnd('/')}/{student.PhotoPath.TrimStart('/')}"
               : null;
            string baseUrlSign = _configuration["ImageBaseUrlSign"] ?? "";
            string signatureUrl = !string.IsNullOrEmpty(student.SignaturePath)
                ? $"{baseUrlSign.TrimEnd('/')}/{student.SignaturePath.TrimStart('/')}"
                : null;

            var (photoBase64, signatureBase64) = await _ImageService.GetPhotoAndSignatureAsync(photoUrl, signatureUrl);

            var model = new AdmitCardViewModel
            {
                ExamRollNo = student.RollNumber,
                RegistrationNo = student.RegistrationNumber,
                CandidateName = student.StudentFullName,
                FatherOrHusbandName = student.FatherName,
                MotherName = student.MotherName,
                DateOfBirth = student.DateOfBirth ?? DateTime.MinValue,
                AadharNo = null, // Optional mapping
                Category = student.FkCasteCategory?.CastCategoryAlias ?? "N/A",
                Gender = student.FkGender?.GenderName ?? "N/A",
                StudyCenterCode = student.FkCollege?.StudyCenterCode,
                StudyCenterName = student.FkCollege?.StudyCenterName,
                ExamCenterCode = "XXXX",//student.TheoryCenterCode,
                ExamCenterName = "XXXXXXXXXX",//student.TheoryCenterName,
                PhotoBase64 = photoBase64,
                ExamSession=student.ExamSession,
                PhotoFileName = student.PhotoPath,
                SignFileName = student.SignaturePath,
                MainSubjects = student.StudentSubjectAppliedMsts
                    .Where(ss => ss.FkSubjectPaper != null &&
                                (ss.SubjectOrder >= 1 && ss.SubjectOrder <= 5))
                    .OrderBy(ss => ss.SubjectOrder)
                    .Select(ss => new SubjectDetail
                    {
                        SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                        SubjectCode = ss.FkSubjectPaper.SubjectPaperCode?.ToString(),
                        ExamDate = null,
                        ExamTime = null
                    }).ToList(),

                AdditionalSubjects = student.StudentSubjectAppliedMsts
                    .Where(ss => ss.FkSubjectPaper != null &&
                                (ss.SubjectOrder == 6 || ss.SubjectOrder == 7))
                    .OrderBy(ss => ss.SubjectOrder)
                    .Select(ss => new SubjectDetail
                    {
                        SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                        SubjectCode = ss.FkSubjectPaper.SubjectPaperCode?.ToString(),
                        ExamDate = null,
                        ExamTime = null
                    }).ToList()
            };

            return model;
        }


        public async Task<AdmitCardViewModel?> GetStudentDocumentDetailsPracticalAsync(string regNo)
        {
            var student = await _context.StudentMsts
                 .Include(s => s.FkCollege)
                 .Include(s => s.FkCasteCategory)
                 .Include(s => s.FkGender)
                 .Include(s => s.FkExamType)
                 .Include(s => s.StudentSubjectAppliedMsts)
                     .ThenInclude(ss => ss.FkSubjectPaper)
                 .FirstOrDefaultAsync(s => s.RegistrationNumber == regNo);

            if (student == null) return null;

            string baseUrlPhoto = _configuration["ImageBaseUrlPhoto"] ?? "";
            string photoUrl = !string.IsNullOrEmpty(student.PhotoPath)
               ? $"{baseUrlPhoto.TrimEnd('/')}/{student.PhotoPath.TrimStart('/')}"
               : null;
            string baseUrlSign = _configuration["ImageBaseUrlSign"] ?? "";
            string signatureUrl = !string.IsNullOrEmpty(student.SignaturePath)
                ? $"{baseUrlSign.TrimEnd('/')}/{student.SignaturePath.TrimStart('/')}"
                : null;

            var (photoBase64, signatureBase64) = await _ImageService.GetPhotoAndSignatureAsync(photoUrl, signatureUrl);

            var model = new AdmitCardViewModel
            {
                ExamRollNo = student.RollNumber,
                RegistrationNo = student.RegistrationNumber,
                CandidateName = student.StudentFullName,
                FatherOrHusbandName = student.FatherName,
                MotherName = student.MotherName,
                DateOfBirth = student.DateOfBirth ?? DateTime.MinValue,
                AadharNo = string.IsNullOrWhiteSpace(student.AadharNumber) ? "" : student.AadharNumber, 
                Category = student.FkCasteCategory?.CastCategoryAlias ?? "N/A",
                Gender = student.FkGender?.GenderName ?? "N/A",
                StudyCenterCode = student.FkCollege?.StudyCenterCode,
                StudyCenterName = student.FkCollege?.StudyCenterName,
                ExamCenterCode = student.PracticalCenterCode,
                ExamCenterName = student.PracticalCenterName,
                ExamSession = student.ExamSession,
                PhotoBase64 = photoBase64,
                SignBase64 = signatureBase64,
                PhotoFileName = student.PhotoPath,
                SignFileName = student.SignaturePath,

                MainSubjects = student.StudentSubjectAppliedMsts
                    .Where(ss =>
                        ss.FkSubjectPaper != null &&
                        ss.FkSubjectPaper.IsPracticalPaper == true &&
                        ss.SubjectOrder >= 1 &&
                        ss.SubjectOrder <= 5)
                    .OrderBy(ss => ss.SubjectOrder)
                    .Select(ss => new SubjectDetail
                    {
                        SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                        SubjectCode = ss.FkSubjectPaper.SubjectPaperCode.ToString(),
                        ExamDate = ss.FkSubjectPaper != null && ss.FkSubjectPaper.PracticalExamDate.HasValue
    ? ss.FkSubjectPaper.PracticalExamDate.Value.ToDateTime(TimeOnly.MinValue)
    : (DateTime?)null,
                        Examday = ss.FkSubjectPaper.PracticalExamDay,
                        ExamTime = ss.FkSubjectPaper.PracticalExamTime,
                        Examshift= ss.FkSubjectPaper?.PracticalExamShift ?? "N/A"
                    }).ToList(),

                AdditionalSubjects = student.StudentSubjectAppliedMsts
                    .Where(ss =>
                        ss.FkSubjectPaper != null &&
                        ss.FkSubjectPaper.IsPracticalPaper == true &&
                        (ss.SubjectOrder == 6 || ss.SubjectOrder == 7))
                    .OrderBy(ss => ss.SubjectOrder)
                    .Select(ss => new SubjectDetail
                    {
                        SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                        SubjectCode = ss.FkSubjectPaper.SubjectPaperCode.ToString(),
                        ExamDate = ss.FkSubjectPaper != null && ss.FkSubjectPaper.PracticalExamDate.HasValue
    ? ss.FkSubjectPaper.PracticalExamDate.Value.ToDateTime(TimeOnly.MinValue)
    : (DateTime?)null,
                        Examday = ss.FkSubjectPaper.PracticalExamDay,
                        ExamTime = ss.FkSubjectPaper.PracticalExamTime,
                        Examshift = ss.FkSubjectPaper?.PracticalExamShift ?? "N/A"
                    }).ToList()
            };

            return model;
        }


        public async Task<AdmitCardViewModel?> GetStudentDocumentDetailsTheoryAsync(string regNo)
        {
            var student = await _context.StudentMsts
                .Include(s => s.FkCollege)
                .Include(s => s.FkCasteCategory)
                .Include(s => s.FkGender)
                .Include(s => s.FkExamType)
                .Include(s => s.StudentSubjectAppliedMsts)
                    .ThenInclude(ss => ss.FkSubjectPaper)
                .FirstOrDefaultAsync(s => s.RegistrationNumber == regNo);

            if (student == null) return null;

            string baseUrlPhoto = _configuration["ImageBaseUrlPhoto"] ?? "";
            string photoUrl = !string.IsNullOrEmpty(student.PhotoPath)
                ? $"{baseUrlPhoto.TrimEnd('/')}/{student.PhotoPath.TrimStart('/')}"
                : null;
            string baseUrlSign = _configuration["ImageBaseUrlSign"] ?? "";
            string signatureUrl = !string.IsNullOrEmpty(student.SignaturePath)
                ? $"{baseUrlSign.TrimEnd('/')}/{student.SignaturePath.TrimStart('/')}"
                : null;

            var (photoBase64, signatureBase64) = await _ImageService.GetPhotoAndSignatureAsync(photoUrl, signatureUrl);

            var model = new AdmitCardViewModel
            {
                ExamRollNo = student.RollNumber,
                RegistrationNo = student.RegistrationNumber,
                CandidateName = student.StudentFullName,
                FatherOrHusbandName = student.FatherName,
                MotherName = student.MotherName,
                DateOfBirth = student.DateOfBirth ?? DateTime.MinValue,
                AadharNo = string.IsNullOrWhiteSpace(student.AadharNumber) ? "" : student.AadharNumber,
                Category = student.FkCasteCategory?.CastCategoryAlias ?? "N/A",
                Gender = student.FkGender?.GenderName ?? "N/A",
                StudyCenterCode = student.FkCollege?.StudyCenterCode,
                StudyCenterName = student.FkCollege?.StudyCenterName,
                ExamSession = student.ExamSession,
                ExamCenterCode = student.TheoryCenterCode,
                ExamCenterName = student.TheoryCenterName,
                PhotoBase64 = photoBase64,
                SignBase64= signatureBase64,
                PhotoFileName=student.PhotoPath,
                SignFileName=student.SignaturePath,

                MainSubjects = student.StudentSubjectAppliedMsts
                    .Where(ss =>
                        ss.FkSubjectPaper != null  &&
                        ss.SubjectOrder >= 1 &&
                        ss.SubjectOrder <= 5)
                    .OrderBy(ss => ss.SubjectOrder)
                    .Select(ss => new SubjectDetail
                    {
                        SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                        SubjectCode = ss.FkSubjectPaper.SubjectPaperCode?.ToString(),
                        ExamDate = ss.FkSubjectPaper != null && ss.FkSubjectPaper.TheoryExamDate.HasValue
    ? ss.FkSubjectPaper.TheoryExamDate.Value.ToDateTime(TimeOnly.MinValue)
    : (DateTime?)null,
                        Examday=ss.FkSubjectPaper.TheoryExamDay,
                        ExamTime = ss.FkSubjectPaper.TheoryExamTime,
                        Examshift= ss.FkSubjectPaper?.TheoryExamShift ?? "N/A"
                    }).ToList(),

                AdditionalSubjects = student.StudentSubjectAppliedMsts
                    .Where(ss =>
                        ss.FkSubjectPaper != null &&
                        (ss.SubjectOrder == 6 || ss.SubjectOrder == 7))
                    .OrderBy(ss => ss.SubjectOrder)
                    .Select(ss => new SubjectDetail
                    {
                        SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                        SubjectCode = ss.FkSubjectPaper.SubjectPaperCode?.ToString(),
                        ExamDate = ss.FkSubjectPaper != null && ss.FkSubjectPaper.TheoryExamDate.HasValue
    ? ss.FkSubjectPaper.TheoryExamDate.Value.ToDateTime(TimeOnly.MinValue)
    : (DateTime?)null,
                        Examday = ss.FkSubjectPaper.TheoryExamDay,
                        ExamTime = ss.FkSubjectPaper.TheoryExamTime,
                        Examshift = ss.FkSubjectPaper?.TheoryExamShift ?? "N/A"
                    }).ToList()
            };

            return model;
        }


        public async Task<List<AdmitCardViewModel?>> GetAllStudentDocumentDetailsAsync(string collegeCode)
        {
            var students = await _context.StudentMsts
                .Include(s => s.FkCollege)
                .Include(s => s.FkCasteCategory)
                .Include(s => s.FkGender)
                .Include(s => s.FkExamType)
                .Include(s => s.StudentSubjectAppliedMsts)
                    .ThenInclude(ss => ss.FkSubjectPaper)
                .Where(s => s.FkCollege.StudyCenterCode == collegeCode)
                .ToListAsync();

            if (students == null || !students.Any())
                return new List<AdmitCardViewModel?>();

            string baseUrlPhoto = _configuration["ImageBaseUrlPhoto"] ?? "";
            string baseUrlSign = _configuration["ImageBaseUrlSign"] ?? "";
            var admitCardList = new List<AdmitCardViewModel?>();

            foreach (var student in students)
            {
                string photoUrl = !string.IsNullOrEmpty(student.PhotoPath)
                    ? $"{baseUrlPhoto.TrimEnd('/')}/{student.PhotoPath.TrimStart('/')}"
                    : null;

                string signatureUrl = !string.IsNullOrEmpty(student.SignaturePath)
                    ? $"{baseUrlSign.TrimEnd('/')}/{student.SignaturePath.TrimStart('/')}"
                    : null;

                var (photoBase64, signatureBase64) = await _ImageService.GetPhotoAndSignatureAsync(photoUrl, signatureUrl);

                var model = new AdmitCardViewModel
                {
                    ExamRollNo = student.RollNumber,
                    RegistrationNo = student.RegistrationNumber,
                    CandidateName = student.StudentFullName,
                    FatherOrHusbandName = student.FatherName,
                    MotherName = student.MotherName,
                    DateOfBirth = student.DateOfBirth ?? DateTime.MinValue,
                    AadharNo = null, // Optional
                    Category = student.FkCasteCategory?.CastCategoryAlias ?? "N/A",
                    Gender = student.FkGender?.GenderName ?? "N/A",
                    StudyCenterCode = student.FkCollege?.StudyCenterCode,
                    StudyCenterName = student.FkCollege?.StudyCenterName,
                    ExamCenterCode = "XXXX",//student.TheoryCenterCode,
                    ExamCenterName = "XXXXXXXXXX",//student.TheoryCenterName,
                    PhotoBase64 = photoBase64,
                    ExamSession = student.ExamSession,
                    PhotoFileName = student.PhotoPath,
                    SignFileName = student.SignaturePath,
                    MainSubjects = student.StudentSubjectAppliedMsts
                        .Where(ss =>
                            ss.FkSubjectPaper != null &&
                            ss.SubjectOrder >= 1 &&
                            ss.SubjectOrder <= 5)
                        .OrderBy(ss => ss.SubjectOrder)
                        .Select(ss => new SubjectDetail
                        {
                            SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                            SubjectCode = ss.FkSubjectPaper.SubjectPaperCode?.ToString(),
                            ExamDate = null,
                            ExamTime = null
                        }).ToList(),

                    AdditionalSubjects = student.StudentSubjectAppliedMsts
                        .Where(ss =>
                            ss.FkSubjectPaper != null &&
                            (ss.SubjectOrder == 6 || ss.SubjectOrder == 7))
                        .OrderBy(ss => ss.SubjectOrder)
                        .Select(ss => new SubjectDetail
                        {
                            SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                            SubjectCode = ss.FkSubjectPaper.SubjectPaperCode?.ToString(),
                            ExamDate = null,
                            ExamTime = null
                        }).ToList()
                };

                admitCardList.Add(model);
            }

            return admitCardList;
        }

        /// <summary>
        /// all theory
        /// </summary>
        /// <param name="collegeCode"></param>
        /// <returns></returns>
        public async Task<List<AdmitCardViewModel?>> GetAllStudentDocumentDetailsTheoryAsync(string collegeCode)
        {
            var students = await _context.StudentMsts
                .Include(s => s.FkCollege)
                .Include(s => s.FkCasteCategory)
                .Include(s => s.FkGender)
                .Include(s => s.FkExamType)
                .Include(s => s.StudentSubjectAppliedMsts)
                    .ThenInclude(ss => ss.FkSubjectPaper)
                .Where(s => s.FkCollege.StudyCenterCode == collegeCode)
                .ToListAsync();

            if (students == null || !students.Any())
                return new List<AdmitCardViewModel?>();

            string baseUrlPhoto = _configuration["ImageBaseUrlPhoto"] ?? "";
            string baseUrlSign = _configuration["ImageBaseUrlSign"] ?? "";
            var admitCardList = new List<AdmitCardViewModel?>();

            foreach (var student in students)
            {
                string photoUrl = !string.IsNullOrEmpty(student.PhotoPath)
                    ? $"{baseUrlPhoto.TrimEnd('/')}/{student.PhotoPath.TrimStart('/')}"
                    : null;

                string signatureUrl = !string.IsNullOrEmpty(student.SignaturePath)
                    ? $"{baseUrlSign.TrimEnd('/')}/{student.SignaturePath.TrimStart('/')}"
                    : null;

                var (photoBase64, signatureBase64) = await _ImageService.GetPhotoAndSignatureAsync(photoUrl, signatureUrl);

                var model = new AdmitCardViewModel
                {
                    ExamRollNo = student.RollNumber,
                    RegistrationNo = student.RegistrationNumber,
                    CandidateName = student.StudentFullName,
                    FatherOrHusbandName = student.FatherName,
                    MotherName = student.MotherName,
                    DateOfBirth = student.DateOfBirth ?? DateTime.MinValue,
                    AadharNo = null, // Optional
                    Category = student.FkCasteCategory?.CastCategoryAlias ?? "N/A",
                    Gender = student.FkGender?.GenderName ?? "N/A",
                    StudyCenterCode = student.FkCollege?.StudyCenterCode,
                    StudyCenterName = student.FkCollege?.StudyCenterName,
                    ExamCenterCode = student.TheoryCenterCode,
                    ExamCenterName = student.TheoryCenterName,
                    ExamSession = student.ExamSession,
                    PhotoBase64 = photoBase64,
                    SignBase64= signatureBase64,
                    PhotoFileName = student.PhotoPath,
                    SignFileName = student.SignaturePath,

                    MainSubjects = student.StudentSubjectAppliedMsts
                        .Where(ss =>
                            ss.FkSubjectPaper != null &&
                            ss.SubjectOrder >= 1 &&
                            ss.SubjectOrder <= 5)
                        .OrderBy(ss => ss.SubjectOrder)
                        .Select(ss => new SubjectDetail
                        {
                            SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                            SubjectCode = ss.FkSubjectPaper.SubjectPaperCode?.ToString(),
                            ExamDate = ss.FkSubjectPaper != null && ss.FkSubjectPaper.TheoryExamDate.HasValue
    ? ss.FkSubjectPaper.TheoryExamDate.Value.ToDateTime(TimeOnly.MinValue)
    : (DateTime?)null,
                            Examday = ss.FkSubjectPaper.TheoryExamDay,
                            ExamTime = ss.FkSubjectPaper.TheoryExamTime,
                            Examshift = ss.FkSubjectPaper?.TheoryExamShift ?? "N/A"
                        }).ToList(),

                    AdditionalSubjects = student.StudentSubjectAppliedMsts
                        .Where(ss =>
                            ss.FkSubjectPaper != null  &&
                            (ss.SubjectOrder == 6 || ss.SubjectOrder == 7))
                        .OrderBy(ss => ss.SubjectOrder)
                        .Select(ss => new SubjectDetail
                        {
                            SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                            SubjectCode = ss.FkSubjectPaper.SubjectPaperCode?.ToString(),
                            ExamDate = ss.FkSubjectPaper != null && ss.FkSubjectPaper.TheoryExamDate.HasValue
    ? ss.FkSubjectPaper.TheoryExamDate.Value.ToDateTime(TimeOnly.MinValue)
    : (DateTime?)null,
                            Examday = ss.FkSubjectPaper.TheoryExamDay,
                            ExamTime = ss.FkSubjectPaper.TheoryExamTime,
                            Examshift = ss.FkSubjectPaper?.TheoryExamShift ?? "N/A"
                        }).ToList()
                };

                admitCardList.Add(model);
            }

            return admitCardList;
        }

        /// <summary>
        /// all practical
        /// </summary>
        /// <param name="collegeCode"></param>
        /// <returns></returns>
        public async Task<List<AdmitCardViewModel?>> GetAllStudentDocumentDetailsPracticalAsync(string collegeCode)
        {
            var students = await _context.StudentMsts
                .Include(s => s.FkCollege)
                .Include(s => s.FkCasteCategory)
                .Include(s => s.FkGender)
                .Include(s => s.FkExamType)
                .Include(s => s.StudentSubjectAppliedMsts)
                    .ThenInclude(ss => ss.FkSubjectPaper)
                .Where(s => s.FkCollege.StudyCenterCode == collegeCode)
                .ToListAsync();

            if (students == null || !students.Any())
                return new List<AdmitCardViewModel?>();


            string baseUrlPhoto = _configuration["ImageBaseUrlPhoto"] ?? "";
            string baseUrlSign = _configuration["ImageBaseUrlSign"] ?? "";
            var admitCardList = new List<AdmitCardViewModel?>();

            foreach (var student in students)
            {
                string photoUrl = !string.IsNullOrEmpty(student.PhotoPath)
                    ? $"{baseUrlPhoto.TrimEnd('/')}/{student.PhotoPath.TrimStart('/')}"
                    : null;

                string signatureUrl = !string.IsNullOrEmpty(student.SignaturePath)
                    ? $"{baseUrlSign.TrimEnd('/')}/{student.SignaturePath.TrimStart('/')}"
                    : null;

                var (photoBase64, signatureBase64) = await _ImageService.GetPhotoAndSignatureAsync(photoUrl, signatureUrl);

                var model = new AdmitCardViewModel
                {
                    ExamRollNo = student.RollNumber,
                    RegistrationNo = student.RegistrationNumber,
                    CandidateName = student.StudentFullName,
                    FatherOrHusbandName = student.FatherName,
                    MotherName = student.MotherName,
                    DateOfBirth = student.DateOfBirth ?? DateTime.MinValue,
                    AadharNo = null,
                    Category = student.FkCasteCategory?.CastCategoryAlias ?? "N/A",
                    Gender = student.FkGender?.GenderName ?? "N/A",
                    StudyCenterCode = student.FkCollege?.StudyCenterCode,
                    StudyCenterName = student.FkCollege?.StudyCenterName,
                    ExamCenterCode = student.PracticalCenterCode,
                    ExamCenterName = student.PracticalCenterName,
                    PhotoBase64 = photoBase64,
                    SignBase64= signatureBase64,
                    ExamSession = student.ExamSession,
                    PhotoFileName = student.PhotoPath,
                    SignFileName = student.SignaturePath,
                    MainSubjects = student.StudentSubjectAppliedMsts
                        .Where(ss =>
                            ss.FkSubjectPaper != null &&
                            ss.FkSubjectPaper.IsPracticalPaper == true &&
                            ss.SubjectOrder >= 1 &&
                            ss.SubjectOrder <= 5)
                        .OrderBy(ss => ss.SubjectOrder)
                        .Select(ss => new SubjectDetail
                        {
                            SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                            SubjectCode = ss.FkSubjectPaper.SubjectPaperCode?.ToString(),
                            ExamDate = ss.FkSubjectPaper != null && ss.FkSubjectPaper.PracticalExamDate.HasValue
    ? ss.FkSubjectPaper.PracticalExamDate.Value.ToDateTime(TimeOnly.MinValue)
    : (DateTime?)null,
                            Examday = ss.FkSubjectPaper.PracticalExamDay,
                            ExamTime = ss.FkSubjectPaper.PracticalExamTime,
                            Examshift = ss.FkSubjectPaper?.PracticalExamShift ?? "N/A"
                        }).ToList(),

                    AdditionalSubjects = student.StudentSubjectAppliedMsts
                        .Where(ss =>
                            ss.FkSubjectPaper != null &&
                            ss.FkSubjectPaper.IsPracticalPaper == true &&
                            (ss.SubjectOrder == 6 || ss.SubjectOrder == 7))
                        .OrderBy(ss => ss.SubjectOrder)
                        .Select(ss => new SubjectDetail
                        {
                            SubjectName = ss.FkSubjectPaper.SubjectPaperName,
                            SubjectCode = ss.FkSubjectPaper.SubjectPaperCode?.ToString(),
                            ExamDate = ss.FkSubjectPaper != null && ss.FkSubjectPaper.PracticalExamDate.HasValue
    ? ss.FkSubjectPaper.PracticalExamDate.Value.ToDateTime(TimeOnly.MinValue)
    : (DateTime?)null,
                            Examday = ss.FkSubjectPaper.PracticalExamDay,
                            ExamTime = ss.FkSubjectPaper.PracticalExamTime,
                            Examshift = ss.FkSubjectPaper?.PracticalExamShift ?? "N/A"
                        }).ToList()
                };

                if ((model.MainSubjects != null && model.MainSubjects.Any()) ||
                    (model.AdditionalSubjects != null && model.AdditionalSubjects.Any()))
                {
                    admitCardList.Add(model);
                }
            }

            return admitCardList;
        }

        /// <summary>
        /// Active documents links  
        /// </summary>
        /// <returns></returns>
        public async Task<List<ActiveDocumentsLink>> GetActiveDocumentLinksAsync()
        {
            var result = await _context.LinkMsts
                .Where(x => x.IsActive == true)
                .Select(x => new ActiveDocumentsLink
                {
                    DocumentUrl = x.LinkPath,
                    DocumentName = x.LinkName,
                    DocumentMessage = x.LinkMessage,
                    CreatedOn = DateTime.Now, // Or replace if your table has a real datetime field,
                    RoleName= x.RoleName ?? "N/A"
                })
                .ToListAsync();

            return result;
        }
        /// <summary>
        /// Active document notifications
        /// </summary>
        /// <returns></returns>
        public async Task<List<NotificationMst>> GetActiveNotificationAsync()
        {
            var Notifications = await _context.NotificationMsts
                .Where(n => n.IsActive == true)
                .OrderByDescending(n => n.CreatedOn)
                .ToListAsync();
            return Notifications;
        }

        public async Task UpdateStudentDownloadAsync(string registrationNumber, string admitCardType)
        {
            var student = await _context.StudentMsts
                .FirstOrDefaultAsync(s => s.RegistrationNumber == registrationNumber);

            if (admitCardType == "Dummy" && student != null)
            {
                student.IsStudentDummyDownload = true;
                await _context.SaveChangesAsync();

            }
            if (admitCardType == "Theory" && student != null)
            {
                student.IsStudentTheoryDownload = true;
                await _context.SaveChangesAsync();

            }
            if (admitCardType == "Practical" && student != null)
            {
                student.IsStudentPracticaldownload = true;
                await _context.SaveChangesAsync();

            }
          
        }
        public async Task UpdateCollegeDownloadAsync(string registrationNumber, string admitCardType)
        {
            var student = await _context.StudentMsts
                .FirstOrDefaultAsync(s => s.RegistrationNumber == registrationNumber);

            if (admitCardType == "Dummy" && student != null)
            {
                student.IsCollegeDummyDownload = true;
                await _context.SaveChangesAsync();

            }
            if (admitCardType == "Theory" && student != null)
            {
                student.IsCollegeTheoryDownload = true;
                await _context.SaveChangesAsync();

            }
            if (admitCardType == "Practical" && student != null)
            {
                student.IsCollegePracticaldownload = true;
                await _context.SaveChangesAsync();

            }

        }


        public async Task UpdateCollegeDownloadForAllAsync(string collegeCode, string admitCardType)
        {
            // Step 1: Get the CollegeId from CollegeCode
            var collegeId = await _context.CollegeMsts
                .Where(c => c.StudyCenterCode == collegeCode)
                .Select(c => c.PkCollegeId)
                .FirstOrDefaultAsync();

            if (collegeId == 0)
                throw new Exception("College not found for the given code.");

            // Step 2: Bulk update students
            if (admitCardType == "Dummy")
            {
                await _context.StudentMsts
                    .Where(s => s.FkCollegeId == collegeId)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsCollegeDummyDownload, true));
            }
            else if (admitCardType == "Theory")
            {
                await _context.StudentMsts
                    .Where(s => s.FkCollegeId == collegeId)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsCollegeTheoryDownload, true));
            }
            else if (admitCardType == "Practical")
            {
                await _context.StudentMsts
                    .Where(s => s.FkCollegeId == collegeId)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsCollegePracticaldownload, true));
            }
        }

    }
}
