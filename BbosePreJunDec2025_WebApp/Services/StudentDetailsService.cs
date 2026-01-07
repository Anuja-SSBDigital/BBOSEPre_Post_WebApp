using BbosePreJunDec2025_WebApp.DTO;
using BbosePreJunDec2025_WebApp.EntityModels;
using BbosePreJunDec2025_WebApp.ServiceContracts;
using BbosePreJunDec2025_WebApp.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BbosePreJunDec2025_WebApp.Services
{
    public class StudentDetailsService: IStudentDetailsService
    {

        public readonly Bbose_PreDatabase _context;
        private readonly IImageService _ImageService;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        public StudentDetailsService(Bbose_PreDatabase context, IImageService imageService,IConfiguration configuration, IWebHostEnvironment env)
        {
            _context = context;
            _ImageService = imageService;
            _configuration= configuration;
            _env = env;


        }
        public async Task<List<StudentBasicInfoDto>> GetStudentsByCollegeCodeAsync(string collegeCode)
        {
            var students = await _context.StudentMsts
                .Where(s => s.FkCollege != null && s.FkCollege.StudyCenterCode == collegeCode)
                .Select(s => new StudentBasicInfoDto
                {
                    StudentFullName = s.StudentFullName,
                    FatherName = s.FatherName,
                    RegistrationNumber = s.RegistrationNumber
                })
                .ToListAsync();

            return students;
        }

        public async Task<StudentDetailsDto?> GetStudentDetailsByRegistrationNoAsync(string regNo)
        {
            // Step 1: Fetch the student entity from DB
            var student = await _context.StudentMsts
                .Include(s => s.FkGender)
                .Include(s => s.FkCasteCategory)
                .Include(s=>s.FkCollege)
                .FirstOrDefaultAsync(s => s.RegistrationNumber == regNo);

            if (student == null)
                return null;
            // Construct full URLs from base + relative path
            string baseUrlPhoto = _configuration["ImageBaseUrlPhoto"] ?? ""; // e.g., "https://yourdomain.com/images"

            string photoUrl = !string.IsNullOrEmpty(student.PhotoPath)
                ? $"{baseUrlPhoto.TrimEnd('/')}/{student.PhotoPath.TrimStart('/')}"
                : null;
            string baseUrlSign = _configuration["ImageBaseUrlSign"] ?? "";
            string signatureUrl = !string.IsNullOrEmpty(student.SignaturePath)
                ? $"{baseUrlSign.TrimEnd('/')}/{student.SignaturePath.TrimStart('/')}"
                : null;

            var (photoBase64, signatureBase64) = await _ImageService.GetPhotoAndSignatureAsync(photoUrl, signatureUrl);

            // Step 3: Map to DTO
            return new StudentDetailsDto
            {
                PkStudentId = student.PkStudentId,
                RegistrationNumber = student.RegistrationNumber,
                StudentFullName = student.StudentFullName,
                FatherName = student.FatherName,
                MotherName = student.MotherName,
                DateOfBirth = student.DateOfBirth,
                FkGenderId = student.FkGenderId,
                GenderName = student.FkGender?.GenderName,
                FkCasteCategoryId = student.FkCasteCategoryId,
                CasteCategoryName = student.FkCasteCategory?.CasteCategoryName,
                MobileNo = student.MobileNo,
                EmailId = student.EmailId,
                Address = student.Address,
                Photopath = student.PhotoPath,
                SignaturePath = student.SignaturePath,
                Imagebase64 = photoBase64,
                Signbase64 = signatureBase64,
                PhotoFileName = student.PhotoPath,
                SignFileName = student.SignaturePath,
                CollegeName = student.FkCollege?.StudyCenterName ?? string.Empty,
                CollegeCode = student.FkCollege?.StudyCenterCode ?? string.Empty

            };
        }

        public async Task<(bool IsSuccess, string Message)> UpdateStudentAsync(StudentDetailsDto dto, IFormFile? photoFile, IFormFile? signFile)
        {
            var student = await _context.StudentMsts.FindAsync(dto.PkStudentId);
            if (student == null)
                return (false, "Student not found.");

            bool isPhotoOrSignUpdated = false;

            // === Handle Photo ===
            if (photoFile != null && photoFile.Length > 0)
            {
                var photoFileName = $"{Guid.NewGuid()}_{Path.GetFileName(photoFile.FileName)}";
                var photoPath = Path.Combine(_env.WebRootPath, "images", "Photo", photoFileName);
                using (var stream = new FileStream(photoPath, FileMode.Create))
                {
                    await photoFile.CopyToAsync(stream);
                }
                student.PhotoPath = $"{photoFileName}";
                isPhotoOrSignUpdated = true;
            }

            // === Handle Signature ===
            if (signFile != null && signFile.Length > 0)
            {
                var signFileName = $"{Guid.NewGuid()}_{Path.GetFileName(signFile.FileName)}";
                var signPath = Path.Combine(_env.WebRootPath, "images", "Sign", signFileName);
                using (var stream = new FileStream(signPath, FileMode.Create))
                {
                    await signFile.CopyToAsync(stream);
                }
                student.SignaturePath = $"{signFileName}";
                isPhotoOrSignUpdated = true;
            }

            // === Check restricted field changes ===
            var restrictedChanges = new Dictionary<string, bool>
    {
        { "StudentFullName", dto.StudentFullName?.Trim() != student.StudentFullName?.Trim() },
        { "FatherName", dto.FatherName?.Trim() != student.FatherName?.Trim() },
        { "MotherName", dto.MotherName?.Trim() != student.MotherName?.Trim() },
        { "DateOfBirth", dto.DateOfBirth != student.DateOfBirth }
    };

            var changedRestrictedFields = restrictedChanges.Where(x => x.Value).Select(x => x.Key).ToList();

            // === More than one restricted field changed → reject ===
            if (changedRestrictedFields.Count > 1)
            {
                return (false, "Only one field from Name, Father's Name, Mother's Name, or DOB can be changed at a time.");
            }

            // === If exactly one restricted field changed, check history ===
            if (changedRestrictedFields.Count == 1)
            {
                string changedField = changedRestrictedFields.First();

                if (!string.IsNullOrEmpty(student.UpdatedField) && student.UpdatedField != changedField)
                {
                    string fieldLabel = GetFriendlyFieldName(student.UpdatedField);
                    return (false, $"You have already changed {fieldLabel} earlier. No further changes allowed.");
                }

                // Apply the restricted change
                switch (changedField)
                {
                    case "StudentFullName": student.StudentFullName = dto.StudentFullName?.Trim(); break;
                    case "FatherName": student.FatherName = dto.FatherName?.Trim(); break;
                    case "MotherName": student.MotherName = dto.MotherName?.Trim(); break;
                    case "DateOfBirth": student.DateOfBirth = dto.DateOfBirth; break;
                }

                // Track the change
                if (string.IsNullOrEmpty(student.UpdatedField))
                    student.UpdatedField = changedField;
            }

            // === Always allow updates for other fields ===
            //MapNonRestrictedFields(dto, student);
            bool t = OtherFieldsChanged(dto, student);

            // === Check if any change actually happened ===
            if (isPhotoOrSignUpdated || changedRestrictedFields.Count > 0 || OtherFieldsChanged(dto, student))
            {
                MapNonRestrictedFields(dto, student);
                _context.StudentMsts.Update(student);
                await _context.SaveChangesAsync();

                if (changedRestrictedFields.Count == 1)
                    return (true, $"{GetFriendlyFieldName(changedRestrictedFields.First())} and other details updated successfully.");
                else if (changedRestrictedFields.Count == 0 && isPhotoOrSignUpdated)
                    return (true, "Photo/Signature updated successfully.");
                //else if (changedRestrictedFields.Count == 0 || isPhotoOrSignUpdated || OtherFieldsChanged(dto, student))
                //    return (true, "Photo/Signature updated successfully.");
                else
                    return (true, "Details updated successfully.");
            }

            return (false, "No changes detected.");
        }


        private void MapNonRestrictedFields(StudentDetailsDto dto, StudentMst student)
        {
            student.MobileNo = dto.MobileNo?.Trim();
            student.EmailId = dto.EmailId?.Trim();
            student.Address = dto.Address?.Trim();
            student.FkGenderId = dto.FkGenderId;
            student.FkCasteCategoryId = dto.FkCasteCategoryId;
            student.Address = dto.Address?.Trim();
            // add more allowed fields here if editable
        }
        private bool OtherFieldsChanged(StudentDetailsDto dto, StudentMst student)
        {
            return student.MobileNo?.Trim() != dto.MobileNo?.Trim()
                || student.EmailId?.Trim() != dto.EmailId?.Trim()
                || student.Address?.Trim() != dto.Address?.Trim()
                || student.FkGenderId != dto.FkGenderId
                || student.FkCasteCategoryId != dto.FkCasteCategoryId
                || student.Address != dto.Address;
        }





        public async Task<StudentPreviewViewModel?> GetStudentPreviewAsync(string regno)
        {
            var student = await _context.StudentMsts
        .Include(s => s.FkCollege)
        .Include(s => s.FkGender)
        .Include(s => s.FkCasteCategory)
        .Include(s => s.FkExamType)
        .Include(s => s.StudentSubjectAppliedMsts)
            .ThenInclude(ss => ss.FkSubjectPaper)
        .FirstOrDefaultAsync(s => s.RegistrationNumber == regno);

            if (student == null)
                return null;
            string baseUrlPhoto = _configuration["ImageBaseUrlPhoto"] ?? ""; // e.g., "https://yourdomain.com/images"

            string photoUrl = !string.IsNullOrEmpty(student.PhotoPath)
                ? $"{baseUrlPhoto.TrimEnd('/')}/{student.PhotoPath.TrimStart('/')}"
                : null;
            string baseUrlSign = _configuration["ImageBaseUrlSign"] ?? "";
            string signatureUrl = !string.IsNullOrEmpty(student.SignaturePath)
                ? $"{baseUrlSign.TrimEnd('/')}/{student.SignaturePath.TrimStart('/')}"
                : null;

            var (photoBase64, signatureBase64) = await _ImageService.GetPhotoAndSignatureAsync(photoUrl, signatureUrl);



            var viewModel = new StudentPreviewViewModel
            {
                RegistrationNumber = student.RegistrationNumber,
                StudentFullName = student.StudentFullName,
                FatherName = student.FatherName,
                MotherName = student.MotherName,
                DateOfBirth = student.DateOfBirth,
                GenderName = student.FkGender?.GenderName,
                CasteCategoryName = student.FkCasteCategory?.CasteCategoryName,
                CollegeName = student.FkCollege?.StudyCenterName,
                ExamType = student.FkExamType?.ExamType,
                AdmissionType = student.AdmissionType,
                MobileNo = student.MobileNo,
                EmailId = student.EmailId,
                PhotoPath = student.PhotoPath,
                SignaturePath = student.SignaturePath,
                Address = student.Address,
                PinCode = student.PinCode,
                PhotoBase64 = photoBase64,
                SignBase64 = signatureBase64,
                Subjects = student.StudentSubjectAppliedMsts
          .Where(sub => sub.FkSubjectPaper != null)
          .OrderBy(sub => sub.FkSubjectPaper.SubjectPaperCode)
          .Select(sub => new SubjectDto
          {
              SubjectName = sub.FkSubjectPaper.SubjectPaperName,
              SubjectCode = sub.FkSubjectPaper.SubjectPaperCode
          })
          .ToList()
            };

            return viewModel; 
        }
        public async Task<(string PhotoPath, string SignPath)> GetPhotoSignPath(string regno)
        {
            var candidate = await _context.StudentMsts
                .Where(s => s.RegistrationNumber == regno)
                .Select(s => new { s.PhotoPath, s.SignaturePath })
                .FirstOrDefaultAsync();

            if (candidate == null)
                return (string.Empty, string.Empty);

            return (candidate.PhotoPath, candidate.SignaturePath);
        }

        public async Task<List<CasteCategoryMst>> GetAllCasteCategoriesAsync()
        {
            return await _context.CasteCategoryMsts.ToListAsync();
        }

        public async Task<List<GenderMst>> GetAllGendersAsync()
        {
            return await _context.GenderMsts.ToListAsync();
        }

        private string GetFriendlyFieldName(string field)
        {
            return field switch
            {
                "StudentFullName" => "Student Name",
                "FatherName" => "Father's Name",
                "MotherName" => "Mother's Name",
                "DateOfBirth" => "Date of Birth",
                _ => field
            };
        }
    }
}

