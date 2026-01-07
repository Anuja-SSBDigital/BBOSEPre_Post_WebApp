using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class StudentSubjectAppliedMst
{
    public int PkSubjectAppliedId { get; set; }

    public int? FkStudentId { get; set; }

    public int? FkSubjectPaperId { get; set; }

    public int? SubjectOrder { get; set; }

    public virtual StudentMst? FkStudent { get; set; }

    public virtual SubjectPaperMst? FkSubjectPaper { get; set; }
}
