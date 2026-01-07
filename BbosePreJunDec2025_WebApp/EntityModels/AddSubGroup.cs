using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class AddSubGroup
{
    public string? RegistrationNo { get; set; }

    public string? SubjectCode { get; set; }

    public string? SubjectName { get; set; }

    public string? Subjectgroup { get; set; }

    public int? FkStuidentid { get; set; }

    public int? FkSubjectpaperid { get; set; }
}
