using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class Bbose_PreDatabase : DbContext
{
    public Bbose_PreDatabase()
    {
    }

    public Bbose_PreDatabase(DbContextOptions<Bbose_PreDatabase> options)
        : base(options)
    {
    }

    public virtual DbSet<AddSubGroup> AddSubGroups { get; set; }

    public virtual DbSet<BboseCollegeLogin> BboseCollegeLogins { get; set; }

    public virtual DbSet<BboseSubjectSchema> BboseSubjectSchemas { get; set; }

    public virtual DbSet<CasteCategoryMst> CasteCategoryMsts { get; set; }

    public virtual DbSet<CollegeMst> CollegeMsts { get; set; }

    public virtual DbSet<DistrictOrderMst> DistrictOrderMsts { get; set; }

    public virtual DbSet<ExamTypeMst> ExamTypeMsts { get; set; }

    public virtual DbSet<ExpulsionDetail> ExpulsionDetails { get; set; }

    public virtual DbSet<FlyDetail> FlyDetails { get; set; }

    public virtual DbSet<FlyInput> FlyInputs { get; set; }

    public virtual DbSet<FlyReceived> FlyReceiveds { get; set; }

    public virtual DbSet<GenderMst> GenderMsts { get; set; }

    public virtual DbSet<InactivePageMst> InactivePageMsts { get; set; }

    public virtual DbSet<InputMark> InputMarks { get; set; }

    public virtual DbSet<LinkMst> LinkMsts { get; set; }

    public virtual DbSet<MarksProcessed> MarksProcesseds { get; set; }

    public virtual DbSet<MasterdataDec2025> MasterdataDec2025s { get; set; }

    public virtual DbSet<MasterdataJune2025> MasterdataJune2025s { get; set; }

    public virtual DbSet<NewcollegeNeedpassword> NewcollegeNeedpasswords { get; set; }

    public virtual DbSet<NotificationMst> NotificationMsts { get; set; }

    public virtual DbSet<NotificationMstBkp> NotificationMstBkps { get; set; }

    public virtual DbSet<ObjectiveMarksInput> ObjectiveMarksInputs { get; set; }

    public virtual DbSet<ObjectiveMarksReceived> ObjectiveMarksReceiveds { get; set; }

    public virtual DbSet<OmrDetail> OmrDetails { get; set; }

    public virtual DbSet<PracticalAttendence> PracticalAttendences { get; set; }

    public virtual DbSet<PracticalAttendenceInput> PracticalAttendenceInputs { get; set; }

    public virtual DbSet<PracticalAttendenceReceived> PracticalAttendenceReceiveds { get; set; }

    public virtual DbSet<PracticalAwardMarksReceived> PracticalAwardMarksReceiveds { get; set; }

    public virtual DbSet<PracticalDetail> PracticalDetails { get; set; }

    public virtual DbSet<PracticalFoilMarksReceived> PracticalFoilMarksReceiveds { get; set; }

    public virtual DbSet<PracticalMarksInput> PracticalMarksInputs { get; set; }

    public virtual DbSet<PublishedResult> PublishedResults { get; set; }

    public virtual DbSet<StudentMst> StudentMsts { get; set; }

    public virtual DbSet<StudentSubjectAppliedMst> StudentSubjectAppliedMsts { get; set; }

    public virtual DbSet<SubjectPaperMst> SubjectPaperMsts { get; set; }

    public virtual DbSet<SubjectiveAwardMarksReceived> SubjectiveAwardMarksReceiveds { get; set; }

    public virtual DbSet<SubjectiveFoilMarksReceived> SubjectiveFoilMarksReceiveds { get; set; }

    public virtual DbSet<SubjectiveMarksInput> SubjectiveMarksInputs { get; set; }

    public virtual DbSet<SubjectiveonlineMarksReceived> SubjectiveonlineMarksReceiveds { get; set; }

    public virtual DbSet<Subjectmst> Subjectmsts { get; set; }

    public virtual DbSet<TheoryAttendence> TheoryAttendences { get; set; }

    public virtual DbSet<TheroyAttendenceInput> TheroyAttendenceInputs { get; set; }

    public virtual DbSet<TheroyAttendenceReceived> TheroyAttendenceReceiveds { get; set; }

    public virtual DbSet<UserMst> UserMsts { get; set; }

    public virtual DbSet<UserRoleMst> UserRoleMsts { get; set; }

 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Latin1_General_CI_AI");

        modelBuilder.Entity<AddSubGroup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Add_sub_group");

            entity.Property(e => e.FkStuidentid).HasColumnName("fk_stuidentid");
            entity.Property(e => e.FkSubjectpaperid).HasColumnName("fk_subjectpaperid");
            entity.Property(e => e.RegistrationNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Registration_No");
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SubjectName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Subjectgroup)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("subjectgroup");
        });

        modelBuilder.Entity<BboseCollegeLogin>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Password)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.StudyCentreDistrict)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.StudyCentreName)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BboseSubjectSchema>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Bbose_Subject_Schema");

            entity.Property(e => e.FullMarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Full_marks");
            entity.Property(e => e.PracticalFullMarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Practical_Full_Marks");
            entity.Property(e => e.SlNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SL_NO");
            entity.Property(e => e.SubCode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SubName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SubType)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CasteCategoryMst>(entity =>
        {
            entity.HasKey(e => e.PkCasteCategoryId);

            entity.ToTable("CasteCategory_Mst");

            entity.Property(e => e.PkCasteCategoryId).HasColumnName("Pk_CasteCategoryId");
            entity.Property(e => e.CastCategoryAlias)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CasteCategoryName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CollegeMst>(entity =>
        {
            entity.HasKey(e => e.PkCollegeId);

            entity.ToTable("College_Mst");

            entity.Property(e => e.PkCollegeId).HasColumnName("Pk_CollegeId");
            entity.Property(e => e.Division)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterBlock)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterDistrict)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DistrictOrderMst>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DistrictOrder_MST");

            entity.Property(e => e.DistrictCode).HasColumnName("District_code");
            entity.Property(e => e.DistrictNmae)
                .HasMaxLength(50)
                .HasColumnName("District_Nmae");
        });

        modelBuilder.Entity<ExamTypeMst>(entity =>
        {
            entity.HasKey(e => e.PkExamTypeId);

            entity.ToTable("ExamType_Mst");

            entity.Property(e => e.PkExamTypeId).HasColumnName("Pk_ExamTypeId");
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamTypeAlias)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ExpulsionDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Expulsion_Details");

            entity.Property(e => e.Filename)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FlyDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Fly_Details");

            entity.Property(e => e.Filename)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("Fly_Barcode");
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FlyInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FlyInput");

            entity.Property(e => e.BagNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Fly_Barcode");
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Top_Barcode");
        });

        modelBuilder.Entity<FlyReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FlyReceived");

            entity.Property(e => e.BagNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Fly_Barcode");
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Top_Barcode");
        });

        modelBuilder.Entity<GenderMst>(entity =>
        {
            entity.HasKey(e => e.PkGenderId);

            entity.ToTable("Gender_Mst");

            entity.Property(e => e.PkGenderId).HasColumnName("Pk_GenderId");
            entity.Property(e => e.GenderAlias)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.GenderName)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<InactivePageMst>(entity =>
        {
            entity.HasKey(e => e.PkDisabledPageId);

            entity.ToTable("InactivePage_Mst");

            entity.Property(e => e.PkDisabledPageId).HasColumnName("Pk_DisabledPageId");
            entity.Property(e => e.FkRoleId).HasColumnName("Fk_RoleId");
            entity.Property(e => e.PageName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PageUrl)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<InputMark>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Input_Marks");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Fly)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<LinkMst>(entity =>
        {
            entity.HasKey(e => e.PkLinkId);

            entity.ToTable("Link_Mst");

            entity.Property(e => e.PkLinkId).HasColumnName("PK_LinkId");
            entity.Property(e => e.LinkMessage)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.LinkName)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.LinkPath)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MarksProcessed>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MarksProcessed");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Fly)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.ImprovementRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsOldMarks).HasColumnName("isOldMarks");
            entity.Property(e => e.ResultRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterdataDec2025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Masterdata_dec_2025");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Admission_Type");
            entity.Property(e => e.Category)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("category");
            entity.Property(e => e.Enrollment)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("enrollment");
            entity.Property(e => e.Examtype)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("EXAMTYPE");
            entity.Property(e => e.FatherName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MotherName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Registration_No");
            entity.Property(e => e.StudentName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterBlock)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Block");
            entity.Property(e => e.StudyCenterCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Code");
            entity.Property(e => e.StudyCenterDistrict)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Study_Center_District");
            entity.Property(e => e.StudyCenterName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Name");
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SubjectName)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterdataJune2025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Masterdata_june_2025");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Admission_Type");
            entity.Property(e => e.Category)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("category");
            entity.Property(e => e.Enrollment)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("enrollment");
            entity.Property(e => e.Examtype)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("EXAMTYPE");
            entity.Property(e => e.FatherName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MotherName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Registration_No");
            entity.Property(e => e.StudentName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterBlock)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Block");
            entity.Property(e => e.StudyCenterCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Code");
            entity.Property(e => e.StudyCenterDistrict)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Study_Center_District");
            entity.Property(e => e.StudyCenterName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Name");
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SubjectName)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<NewcollegeNeedpassword>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Newcollege_needpassword");

            entity.Property(e => e.Collegecode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("collegecode");
            entity.Property(e => e.Password)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
        });

        modelBuilder.Entity<NotificationMst>(entity =>
        {
            entity.HasKey(e => e.PkNotificationId);

            entity.ToTable("Notification_Mst");

            entity.Property(e => e.PkNotificationId).HasColumnName("Pk_NotificationId");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.FilePath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.NotificationType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<NotificationMstBkp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Notification_Mst_bkp");

            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.FilePath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.NotificationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PkNotificationId)
                .ValueGeneratedOnAdd()
                .HasColumnName("Pk_NotificationId");
        });

        modelBuilder.Entity<ObjectiveMarksInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ObjectiveMarksInput");

            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Barcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ObjectiveMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ObjectiveMarksReceived");

            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Barcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<OmrDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("OMR_Details");

            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.OmrBarcode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("OMR_Barcode");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalAttendence>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_Attendence");

            entity.Property(e => e.Absent)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Filename)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalAttendenceInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_Attendence_Input");

            entity.Property(e => e.AbsentRemarks)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalAttendenceReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_Attendence_Received");

            entity.Property(e => e.AbsentRemarks)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalAwardMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PracticalAwardMarksReceived");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_Details");

            entity.Property(e => e.Filename)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalFoilMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PracticalFoilMarksReceived");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalMarksInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PracticalMarksInput");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PublishedResult>(entity =>
        {
            entity.HasKey(e => e.PkResultPublishedId);

            entity.ToTable("PublishedResult");

            entity.Property(e => e.PkResultPublishedId).HasColumnName("Pk_ResultPublishedId");
            entity.Property(e => e.BlockedRemarks)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.FatherName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.GrandTotal)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ImprovementRemarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.MotherName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.PracticalMarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ResultRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ResultUpdateRemarks)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SignaturePath)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.StudentFullname)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterCodeName)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.SubjectName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TheoryMarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TotalMarks)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StudentMst>(entity =>
        {
            entity.HasKey(e => e.PkStudentId);

            entity.ToTable("Student_Mst");

            entity.HasIndex(e => e.RegistrationNumber, "IX_Student_Mst_RegistrationNo");

            entity.Property(e => e.PkStudentId).HasColumnName("Pk_StudentId");
            entity.Property(e => e.AadharNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BlockedRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmailId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EnrollnmentNo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExamSession)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FatherName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FkCasteCategoryId).HasColumnName("Fk_CasteCategoryId");
            entity.Property(e => e.FkCollegeId).HasColumnName("Fk_CollegeId");
            entity.Property(e => e.FkExamTypeId).HasColumnName("Fk_ExamTypeId");
            entity.Property(e => e.FkGenderId).HasColumnName("Fk_GenderId");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MotherName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PracticalCenterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PracticalCenterName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SignaturePath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.StudentFullName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TheoryCenterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TheoryCenterName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedField).HasMaxLength(250);

            entity.HasOne(d => d.FkCasteCategory).WithMany(p => p.StudentMsts)
                .HasForeignKey(d => d.FkCasteCategoryId)
                .HasConstraintName("FK_Student_Mst_CasteCategory_Mst");

            entity.HasOne(d => d.FkCollege).WithMany(p => p.StudentMsts)
                .HasForeignKey(d => d.FkCollegeId)
                .HasConstraintName("FK_Student_Mst_College_Mst");

            entity.HasOne(d => d.FkExamType).WithMany(p => p.StudentMsts)
                .HasForeignKey(d => d.FkExamTypeId)
                .HasConstraintName("FK_Student_Mst_ExamType_Mst");

            entity.HasOne(d => d.FkGender).WithMany(p => p.StudentMsts)
                .HasForeignKey(d => d.FkGenderId)
                .HasConstraintName("FK_Student_Mst_Gender_Mst");
        });

        modelBuilder.Entity<StudentSubjectAppliedMst>(entity =>
        {
            entity.HasKey(e => e.PkSubjectAppliedId);

            entity.ToTable("StudentSubjectApplied_Mst");

            entity.Property(e => e.PkSubjectAppliedId).HasColumnName("Pk_SubjectAppliedId");
            entity.Property(e => e.FkStudentId).HasColumnName("Fk_StudentId");
            entity.Property(e => e.FkSubjectPaperId).HasColumnName("Fk_SubjectPaperId");

            entity.HasOne(d => d.FkStudent).WithMany(p => p.StudentSubjectAppliedMsts)
                .HasForeignKey(d => d.FkStudentId)
                .HasConstraintName("FK_StudentSubjectApplied_Mst_Student_Mst");

            entity.HasOne(d => d.FkSubjectPaper).WithMany(p => p.StudentSubjectAppliedMsts)
                .HasForeignKey(d => d.FkSubjectPaperId)
                .HasConstraintName("FK_StudentSubjectApplied_Mst_SubjectPaper_Mst");
        });

        modelBuilder.Entity<SubjectPaperMst>(entity =>
        {
            entity.HasKey(e => e.PkSubjectPaperId);

            entity.ToTable("SubjectPaper_Mst");

            entity.Property(e => e.PkSubjectPaperId).HasColumnName("Pk_SubjectPaperId");
            entity.Property(e => e.PracticalExamDay)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.PracticalExamShift)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PracticalExamTime)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TheoryExamDay)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.TheoryExamShift)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TheoryExamTime)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SubjectiveAwardMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SubjectiveAwardMarksReceived");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.OnlineFilename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("onlineFilename");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SubjectiveFoilMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SubjectiveFoilMarksReceived");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.OnlineFilename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("onlineFilename");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SubjectiveMarksInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SubjectiveMarksInput");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OnlineFilename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("onlineFilename");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SubjectiveonlineMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SubjectiveonlineMarksReceived");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.OnlineFilename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("onlineFilename");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Subjectmst>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("subjectmst");

            entity.Property(e => e.IsPracticalPaper).HasMaxLength(50);
            entity.Property(e => e.PkSubjectPaperId)
                .HasMaxLength(50)
                .HasColumnName("Pk_SubjectPaperId");
            entity.Property(e => e.PracticalExamDate).HasMaxLength(50);
            entity.Property(e => e.PracticalExamDay).HasMaxLength(50);
            entity.Property(e => e.PracticalExamShift).HasMaxLength(50);
            entity.Property(e => e.PracticalExamTime).HasMaxLength(50);
            entity.Property(e => e.SubjectPaperName).HasMaxLength(50);
            entity.Property(e => e.TheoryExamDay).HasMaxLength(50);
            entity.Property(e => e.TheoryExamShift).HasMaxLength(50);
            entity.Property(e => e.TheoryExamTime).HasMaxLength(50);
        });

        modelBuilder.Entity<TheoryAttendence>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Theory_Attendence");

            entity.Property(e => e.Absent)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Filename)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TheroyAttendenceInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Theroy_Attendence_Input");

            entity.Property(e => e.AbsentRemarks)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TheroyAttendenceReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Theroy_Attendence_Received");

            entity.Property(e => e.AbsentRemarks)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UserMst>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User_Mst__1788CCACCE9BA636");

            entity.ToTable("User_Mst");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CollegeCode).HasMaxLength(50);
            entity.Property(e => e.CollegeName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FkRoleId).HasColumnName("Fk_roleId");
            entity.Property(e => e.FullName).HasMaxLength(255);
            entity.Property(e => e.Ipaddress)
                .HasMaxLength(45)
                .HasColumnName("IPAddress");
            entity.Property(e => e.LoggedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(512);
            entity.Property(e => e.PlainTextPassword).HasMaxLength(255);
            entity.Property(e => e.Salt).HasMaxLength(256);
            entity.Property(e => e.UserAgent).HasMaxLength(1024);
        });

        modelBuilder.Entity<UserRoleMst>(entity =>
        {
            entity.HasKey(e => e.PkRoleId);

            entity.ToTable("UserRole_Mst");

            entity.Property(e => e.PkRoleId).HasColumnName("Pk_RoleId");
            entity.Property(e => e.RoleAlias)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
