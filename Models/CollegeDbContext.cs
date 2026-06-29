using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace college_project.Models;

public partial class CollegeDbContext : DbContext
{
    public CollegeDbContext(DbContextOptions<CollegeDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AcademicYear> AcademicYears { get; set; }

    public virtual DbSet<AccountHead> AccountHeads { get; set; }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<AddressEnquiry> AddressEnquiries { get; set; }

    public virtual DbSet<AppConfigVal> AppConfigVals { get; set; }

    public virtual DbSet<AppDefault> AppDefaults { get; set; }

    public virtual DbSet<AppEnum> AppEnums { get; set; }

    public virtual DbSet<Assignment> Assignments { get; set; }

    public virtual DbSet<AssignmentSubmission> AssignmentSubmissions { get; set; }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<BalanceSheet> BalanceSheets { get; set; }

    public virtual DbSet<Bank> Banks { get; set; }

    public virtual DbSet<BankTransaction> BankTransactions { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<BookIssue> BookIssues { get; set; }

    public virtual DbSet<BookReturn> BookReturns { get; set; }

    public virtual DbSet<Building> Buildings { get; set; }

    public virtual DbSet<BuildingFloor> BuildingFloors { get; set; }

    public virtual DbSet<Bus> Buses { get; set; }

    public virtual DbSet<Chapter> Chapters { get; set; }

    public virtual DbSet<ClassStd> ClassStds { get; set; }

    public virtual DbSet<DailyDiary> DailyDiaries { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<EditHistory> EditHistories { get; set; }

    public virtual DbSet<Elective> Electives { get; set; }

    public virtual DbSet<ElectiveGroup> ElectiveGroups { get; set; }

    public virtual DbSet<ElectiveSubject> ElectiveSubjects { get; set; }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<ExamGrade> ExamGrades { get; set; }

    public virtual DbSet<FeeMaster> FeeMasters { get; set; }

    public virtual DbSet<FinanceAccount> FinanceAccounts { get; set; }

    public virtual DbSet<FinancialYear> FinancialYears { get; set; }

    public virtual DbSet<FinancialYearBalance> FinancialYearBalances { get; set; }

    public virtual DbSet<Floor> Floors { get; set; }

    public virtual DbSet<House> Houses { get; set; }

    public virtual DbSet<IdCardConfigVal> IdCardConfigVals { get; set; }

    public virtual DbSet<Item> Items { get; set; }

    public virtual DbSet<ItemPrice> ItemPrices { get; set; }

    public virtual DbSet<Library> Libraries { get; set; }

    public virtual DbSet<LoginUser> LoginUsers { get; set; }

    public virtual DbSet<LoginUserSchool> LoginUserSchools { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<MessageTemplate> MessageTemplates { get; set; }

    public virtual DbSet<MvcAction> MvcActions { get; set; }

    public virtual DbSet<MvcController> MvcControllers { get; set; }

    public virtual DbSet<OnlinePayment> OnlinePayments { get; set; }

    public virtual DbSet<OrgAccount> OrgAccounts { get; set; }

    public virtual DbSet<OrgEvent> OrgEvents { get; set; }

    public virtual DbSet<OrgInfo> OrgInfos { get; set; }

    public virtual DbSet<PeriodTime> PeriodTimes { get; set; }

    public virtual DbSet<ProfitLoss> ProfitLosses { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    public virtual DbSet<PurchaseItem> PurchaseItems { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<ReceiptMaster> ReceiptMasters { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<Room> Rooms { get; set; }

    public virtual DbSet<Route> Routes { get; set; }

    public virtual DbSet<RouteStop> RouteStops { get; set; }

    public virtual DbSet<Salary> Salaries { get; set; }

    public virtual DbSet<SalaryItem> SalaryItems { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<SaleItem> SaleItems { get; set; }

    public virtual DbSet<School> Schools { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    public virtual DbSet<StaffAttendance> StaffAttendances { get; set; }

    public virtual DbSet<StaffPayment> StaffPayments { get; set; }

    public virtual DbSet<StaffSalaryItem> StaffSalaryItems { get; set; }

    public virtual DbSet<StaffSalaryItemPaid> StaffSalaryItemPaids { get; set; }

    public virtual DbSet<Stage> Stages { get; set; }

    public virtual DbSet<Stop> Stops { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentEnquiry> StudentEnquiries { get; set; }

    public virtual DbSet<StudentFeeConcession> StudentFeeConcessions { get; set; }

    public virtual DbSet<StudentPayment> StudentPayments { get; set; }

    public virtual DbSet<StudentPaymentReceipt> StudentPaymentReceipts { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Sysdiagram> Sysdiagrams { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<TimeTable> TimeTables { get; set; }

    public virtual DbSet<TransactionTable> TransactionTables { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserEnquiry> UserEnquiries { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<VFeeReceiptDetail> VFeeReceiptDetails { get; set; }

    public virtual DbSet<VStudentDashboardDetail> VStudentDashboardDetails { get; set; }

    public virtual DbSet<Vendor> Vendors { get; set; }

    public virtual DbSet<WeekDay> WeekDays { get; set; }

    public virtual DbSet<YearClass> YearClasses { get; set; }

    public virtual DbSet<YearClassExam> YearClassExams { get; set; }

    public virtual DbSet<YearClassExamSubject> YearClassExamSubjects { get; set; }

    public virtual DbSet<YearClassExamSubjectStudent> YearClassExamSubjectStudents { get; set; }

    public virtual DbSet<YearClassFee> YearClassFees { get; set; }

    public virtual DbSet<YearClassItem> YearClassItems { get; set; }

    public virtual DbSet<YearClassStudent> YearClassStudents { get; set; }

    public virtual DbSet<YearClassStudentItem> YearClassStudentItems { get; set; }

    public virtual DbSet<YearClassStudentNonRegularFee> YearClassStudentNonRegularFees { get; set; }

    public virtual DbSet<YearClassStudentOtherFee> YearClassStudentOtherFees { get; set; }

    public virtual DbSet<YearClassSubject> YearClassSubjects { get; set; }

    public virtual DbSet<YearClassSubjectTeacher> YearClassSubjectTeachers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AcademicYear>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AcademicYear_pkey");

            entity.ToTable("AcademicYear");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.YearName).HasMaxLength(50);
        });

        modelBuilder.Entity<AccountHead>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AccountHead_pkey");

            entity.ToTable("AccountHead");

            entity.Property(e => e.AccGrpCode)
                .HasMaxLength(2)
                .IsFixedLength();
            entity.Property(e => e.AccSubGrpCode)
                .HasMaxLength(3)
                .IsFixedLength();
            entity.Property(e => e.AccountName).HasMaxLength(50);
            entity.Property(e => e.LongDescription).HasMaxLength(250);
            entity.Property(e => e.LongDescriptionNoUniCode).HasMaxLength(250);
            entity.Property(e => e.ShortDescription).HasMaxLength(250);
        });

        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Address_pkey");

            entity.ToTable("Address");

            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Hobli).HasMaxLength(50);
            entity.Property(e => e.HouseNo).HasMaxLength(50);
            entity.Property(e => e.LocationOrVillage).HasMaxLength(100);
            entity.Property(e => e.PinCode).HasMaxLength(6);
            entity.Property(e => e.State).HasMaxLength(50);
            entity.Property(e => e.StreetName).HasMaxLength(1000);
            entity.Property(e => e.SubDistOrTq).HasMaxLength(50);
        });

        modelBuilder.Entity<AddressEnquiry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AddressEnquiry_pkey");

            entity.ToTable("AddressEnquiry");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Hobli).HasMaxLength(50);
            entity.Property(e => e.HouseNo).HasMaxLength(50);
            entity.Property(e => e.LocationOrVillage).HasMaxLength(8000);
            entity.Property(e => e.PinCode).HasMaxLength(6);
            entity.Property(e => e.State).HasMaxLength(50);
            entity.Property(e => e.StreetName).HasMaxLength(8000);
            entity.Property(e => e.SubDistOrTq).HasMaxLength(50);
        });

        modelBuilder.Entity<AppConfigVal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AppConfigVal_pkey");

            entity.ToTable("AppConfigVal");

            entity.Property(e => e.ConfigKey).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ValDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ValDecimal).HasPrecision(8, 2);
            entity.Property(e => e.ValMoney).HasPrecision(19, 4);
            entity.Property(e => e.ValString).HasMaxLength(1000);
        });

        modelBuilder.Entity<AppDefault>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AppDefault_pkey");

            entity.ToTable("AppDefault");

            entity.Property(e => e.ColumnName).HasMaxLength(50);
            entity.Property(e => e.DefaultValue).HasMaxLength(250);
            entity.Property(e => e.TableName).HasMaxLength(50);
        });

        modelBuilder.Entity<AppEnum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AppEnum_pkey");

            entity.ToTable("AppEnum");

            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.DisplayValue).HasMaxLength(50);
            entity.Property(e => e.GroupName).HasMaxLength(50);
            entity.Property(e => e.ValueCode).HasMaxLength(20);
        });

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Assignment_pkey");

            entity.ToTable("Assignment");

            entity.Property(e => e.AssignmentDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .IsFixedLength();
            entity.Property(e => e.FilePath).HasMaxLength(250);
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<AssignmentSubmission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AssignmentSubmission_pkey");

            entity.ToTable("AssignmentSubmission");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.FilePath).HasMaxLength(250);
            entity.Property(e => e.Remarks).HasMaxLength(500);
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Attendance_pkey");

            entity.ToTable("Attendance");

            entity.Property(e => e.AttendanceDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.EmployeeCode).HasMaxLength(250);
            entity.Property(e => e.SerialNumber).HasMaxLength(250);
        });

        modelBuilder.Entity<BalanceSheet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BalanceSheet_pkey");

            entity.ToTable("BalanceSheet");

            entity.Property(e => e.BsGrpCode).HasMaxLength(3);
            entity.Property(e => e.GroupName).HasMaxLength(250);
            entity.Property(e => e.GroupNameOtherLang).HasMaxLength(250);
            entity.Property(e => e.GroupNameOtherLangNoUniCode).HasMaxLength(250);
        });

        modelBuilder.Entity<Bank>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Bank_pkey");

            entity.ToTable("Bank");

            entity.Property(e => e.AccountNo).HasMaxLength(25);
            entity.Property(e => e.BankAddress).HasMaxLength(250);
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.Branch).HasMaxLength(50);
            entity.Property(e => e.IfscCode).HasMaxLength(25);
        });

        modelBuilder.Entity<BankTransaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BankTransaction_pkey");

            entity.ToTable("BankTransaction");

            entity.Property(e => e.Amount).HasPrecision(19, 4);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(50);
            entity.Property(e => e.TransactionDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Book_pkey");

            entity.ToTable("Book");

            entity.Property(e => e.Author).HasMaxLength(250);
            entity.Property(e => e.BookName).HasMaxLength(1000);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Price).HasPrecision(19, 4);
            entity.Property(e => e.Quantity).HasPrecision(6, 2);
        });

        modelBuilder.Entity<BookIssue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BookIssue_pkey");

            entity.ToTable("BookIssue");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.LibraryCardNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<BookReturn>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BookReturn_pkey");

            entity.ToTable("BookReturn");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.PenaltyAmount).HasPrecision(19, 4);
        });

        modelBuilder.Entity<Building>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Building_pkey");

            entity.ToTable("Building");

            entity.Property(e => e.BuildingName).HasMaxLength(250);
            entity.Property(e => e.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<BuildingFloor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BuildingFloor_pkey");

            entity.ToTable("BuildingFloor");
        });

        modelBuilder.Entity<Bus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Bus_pkey");

            entity.ToTable("Bus");

            entity.Property(e => e.BusRegNo).HasMaxLength(150);
            entity.Property(e => e.Make).HasMaxLength(50);
            entity.Property(e => e.Model).HasMaxLength(10);
            entity.Property(e => e.PurchaseAmount).HasPrecision(19, 4);
            entity.Property(e => e.TrackingUrl).HasMaxLength(250);
        });

        modelBuilder.Entity<Chapter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Chapter_pkey");

            entity.ToTable("Chapter");

            entity.Property(e => e.ChapterNo).HasMaxLength(15);
            entity.Property(e => e.ChapterTitle).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(250);
        });

        modelBuilder.Entity<ClassStd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ClassStd_pkey");

            entity.ToTable("ClassStd");

            entity.Property(e => e.ClassName).HasMaxLength(50);
            entity.Property(e => e.ColorCode).HasMaxLength(250);
            entity.Property(e => e.LastView).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.StsNumber).HasMaxLength(10);
        });

        modelBuilder.Entity<DailyDiary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("DailyDiary_pkey");

            entity.ToTable("DailyDiary");

            entity.Property(e => e.DairyDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .IsFixedLength();
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Document_pkey");

            entity.ToTable("Document");

            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.DocumentName).HasMaxLength(50);
            entity.Property(e => e.FilePath).HasMaxLength(250);
        });

        modelBuilder.Entity<EditHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("EditHistory_pkey");

            entity.ToTable("EditHistory");

            entity.Property(e => e.EditedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Reason).HasMaxLength(4000);
        });

        modelBuilder.Entity<Elective>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Elective_pkey");

            entity.ToTable("Elective");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ElectiveName).HasMaxLength(1000);
        });

        modelBuilder.Entity<ElectiveGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ElectiveGroup_pkey");

            entity.ToTable("ElectiveGroup");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .IsFixedLength();
            entity.Property(e => e.ElectiveGroupName)
                .HasMaxLength(250)
                .IsFixedLength();
        });

        modelBuilder.Entity<ElectiveSubject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ElectiveSubject_pkey");

            entity.ToTable("ElectiveSubject");
        });

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Exam_pkey");

            entity.ToTable("Exam");

            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.ExamName).HasMaxLength(50);
        });

        modelBuilder.Entity<ExamGrade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ExamGrade_pkey");

            entity.ToTable("ExamGrade");

            entity.Property(e => e.FinalResult).HasMaxLength(250);
            entity.Property(e => e.GradName).HasMaxLength(50);
            entity.Property(e => e.WeightFrom).HasPrecision(6, 2);
            entity.Property(e => e.WeightTo).HasPrecision(6, 2);
        });

        modelBuilder.Entity<FeeMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("FeeMaster_pkey");

            entity.ToTable("FeeMaster");

            entity.Property(e => e.FeeCode)
                .HasMaxLength(3)
                .IsFixedLength();
            entity.Property(e => e.FeeDescription).HasMaxLength(250);
            entity.Property(e => e.FeeName).HasMaxLength(50);
            entity.Property(e => e.FeeSubCode)
                .HasMaxLength(3)
                .IsFixedLength();
        });

        modelBuilder.Entity<FinanceAccount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("FinanceAccount_pkey");

            entity.ToTable("FinanceAccount");

            entity.Property(e => e.AccountHead).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(250);
        });

        modelBuilder.Entity<FinancialYear>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("FinancialYear_pkey");

            entity.ToTable("FinancialYear");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.YearName).HasMaxLength(50);
        });

        modelBuilder.Entity<FinancialYearBalance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("FinancialYearBalance_pkey");

            entity.ToTable("FinancialYearBalance");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.PaymentCloseBal).HasPrecision(19, 4);
            entity.Property(e => e.PaymentOpenBal).HasPrecision(19, 4);
            entity.Property(e => e.ReceiptCloseBal).HasPrecision(19, 4);
            entity.Property(e => e.ReceiptOpenBal).HasPrecision(19, 4);
        });

        modelBuilder.Entity<Floor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Floor_pkey");

            entity.ToTable("Floor");

            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.FloorName).HasMaxLength(250);
        });

        modelBuilder.Entity<House>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("House_pkey");

            entity.ToTable("House");

            entity.Property(e => e.HouseDescription).HasMaxLength(100);
            entity.Property(e => e.HouseName).HasMaxLength(100);
        });

        modelBuilder.Entity<IdCardConfigVal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("IdCardConfigVal_pkey");

            entity.ToTable("IdCardConfigVal");

            entity.Property(e => e.BottomBackground1).HasMaxLength(150);
            entity.Property(e => e.BottomBackground2).HasMaxLength(150);
            entity.Property(e => e.CandidateNameColor).HasMaxLength(50);
            entity.Property(e => e.HeadBackgroundColor).HasMaxLength(250);
            entity.Property(e => e.IdTitle).HasMaxLength(150);
            entity.Property(e => e.SignName).HasMaxLength(250);
            entity.Property(e => e.Stsnumber).HasColumnName("STSNumber");
            entity.Property(e => e.TrustName).HasMaxLength(250);
            entity.Property(e => e.Website).HasMaxLength(3000);
        });

        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Item_pkey");

            entity.ToTable("Item");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.ItemName).HasMaxLength(100);
            entity.Property(e => e.MaxPrice).HasPrecision(19, 4);
            entity.Property(e => e.MinPrice).HasPrecision(19, 4);
            entity.Property(e => e.Price).HasPrecision(19, 4);
        });

        modelBuilder.Entity<ItemPrice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ItemPrice_pkey");

            entity.ToTable("ItemPrice");

            entity.Property(e => e.MaxPrice).HasPrecision(19, 4);
            entity.Property(e => e.MinPrice).HasPrecision(19, 4);
            entity.Property(e => e.Price).HasPrecision(19, 4);
        });

        modelBuilder.Entity<Library>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Library_pkey");

            entity.ToTable("Library");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.LibraryName).HasMaxLength(1000);
            entity.Property(e => e.LibraryNumber).HasMaxLength(250);
            entity.Property(e => e.Location).HasMaxLength(1000);
        });

        modelBuilder.Entity<LoginUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("LoginUser_pkey");

            entity.ToTable("LoginUser");

            entity.Property(e => e.Password).HasMaxLength(1000);
            entity.Property(e => e.PasswordSalt).HasMaxLength(1000);
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        modelBuilder.Entity<LoginUserSchool>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("LoginUserSchool_pkey");

            entity.ToTable("LoginUserSchool");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Message_pkey");

            entity.ToTable("Message");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.UserMessage).HasMaxLength(1000);
        });

        modelBuilder.Entity<MessageTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("MessageTemplate_pkey");

            entity.ToTable("MessageTemplate");

            entity.Property(e => e.TemplateFormat).HasMaxLength(1000);
            entity.Property(e => e.TemplateName).HasMaxLength(250);
        });

        modelBuilder.Entity<MvcAction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("MvcAction_pkey");

            entity.ToTable("MvcAction");

            entity.Property(e => e.ActionName).HasMaxLength(50);
        });

        modelBuilder.Entity<MvcController>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("MvcController_pkey");

            entity.ToTable("MvcController");

            entity.Property(e => e.ControllerName).HasMaxLength(50);
        });

        modelBuilder.Entity<OnlinePayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("OnlinePayment_pkey");

            entity.ToTable("OnlinePayment");

            entity.Property(e => e.Amount).HasPrecision(8, 2);
            entity.Property(e => e.CreatedBy).HasMaxLength(20);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.OrderDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.OrderId).HasMaxLength(100);
            entity.Property(e => e.PaymentDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.PaymentId).HasMaxLength(100);
            entity.Property(e => e.PaymentMethod).HasMaxLength(250);
            entity.Property(e => e.PhoneNumber).HasMaxLength(15);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(250);
        });

        modelBuilder.Entity<OrgAccount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("OrgAccount_pkey");

            entity.ToTable("OrgAccount");

            entity.Property(e => e.Balance).HasPrecision(19, 4);
        });

        modelBuilder.Entity<OrgEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("OrgEvent_pkey");

            entity.ToTable("OrgEvent");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.EndDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.EventName).HasMaxLength(250);
            entity.Property(e => e.StartDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<OrgInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("OrgInfo_pkey");

            entity.ToTable("OrgInfo");

            entity.Property(e => e.BannerPath).HasMaxLength(1000);
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.LogoPath).HasMaxLength(1000);
            entity.Property(e => e.OrgName).HasMaxLength(250);
            entity.Property(e => e.OrgShortName).HasMaxLength(50);
            entity.Property(e => e.Phone1).HasMaxLength(15);
            entity.Property(e => e.Phone2).HasMaxLength(15);
            entity.Property(e => e.Website).HasMaxLength(50);
        });

        modelBuilder.Entity<PeriodTime>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PeriodTime_pkey");

            entity.ToTable("PeriodTime");

            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.PeriodName).HasMaxLength(250);
        });

        modelBuilder.Entity<ProfitLoss>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ProfitLoss_pkey");

            entity.ToTable("ProfitLoss");

            entity.Property(e => e.GroupName).HasMaxLength(250);
            entity.Property(e => e.GroupNameOtherLang).HasMaxLength(250);
            entity.Property(e => e.GroupNameOtherLanguNoUniCode).HasMaxLength(250);
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Purchase_pkey");

            entity.ToTable("Purchase");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<PurchaseItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PurchaseItem_pkey");

            entity.ToTable("PurchaseItem");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Price).HasPrecision(19, 4);
            entity.Property(e => e.Quantity).HasPrecision(6, 2);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Question_pkey");

            entity.ToTable("Question");
        });

        modelBuilder.Entity<ReceiptMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ReceiptMaster_pkey");

            entity.ToTable("ReceiptMaster");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ReceiptDisplay).HasMaxLength(50);
            entity.Property(e => e.ReceiptName).HasMaxLength(50);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Role_pkey");

            entity.ToTable("Role");

            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.RoleCode).HasMaxLength(10);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RolePermission_pkey");

            entity.ToTable("RolePermission");
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Room_pkey");

            entity.ToTable("Room");

            entity.Property(e => e.ChargeAmt).HasPrecision(19, 4);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.RoomNameOrNum).HasMaxLength(250);
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Route_pkey");

            entity.ToTable("Route");

            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.RouteNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<RouteStop>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RouteStop_pkey");

            entity.ToTable("RouteStop");

            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.PickupTime).HasColumnName("PIckupTime");
        });

        modelBuilder.Entity<Salary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Salary_pkey");

            entity.ToTable("Salary");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(250);
        });

        modelBuilder.Entity<SalaryItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SalaryItem_pkey");

            entity.ToTable("SalaryItem");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Percentage).HasPrecision(6, 2);
            entity.Property(e => e.SalaryItemName).HasMaxLength(250);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Sale_pkey");

            entity.ToTable("Sale");

            entity.Property(e => e.CgstTotal).HasPrecision(19, 4);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.DiscountAmount).HasPrecision(19, 4);
            entity.Property(e => e.DiscountPercentage).HasPrecision(4, 2);
            entity.Property(e => e.SaleDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.SgstTotal).HasPrecision(19, 4);
            entity.Property(e => e.SubTotal).HasPrecision(19, 4);
            entity.Property(e => e.TotalAmount).HasPrecision(19, 4);
        });

        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SaleItem_pkey");

            entity.ToTable("SaleItem");

            entity.Property(e => e.Amount).HasPrecision(19, 4);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Gst)
                .HasPrecision(19, 4)
                .HasColumnName("GST");
            entity.Property(e => e.Price).HasPrecision(19, 4);
            entity.Property(e => e.Quantity).HasPrecision(6, 2);
        });

        modelBuilder.Entity<School>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("School_pkey");

            entity.ToTable("School");

            entity.Property(e => e.BannerPath).HasMaxLength(1000);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.DiseCode).HasMaxLength(250);
            entity.Property(e => e.HeadSign1).HasMaxLength(1000);
            entity.Property(e => e.HeadSign2).HasMaxLength(1000);
            entity.Property(e => e.LogoPath).HasMaxLength(1000);
            entity.Property(e => e.Medium).HasMaxLength(10);
            entity.Property(e => e.MobileNo1).HasMaxLength(10);
            entity.Property(e => e.MobileNo2).HasMaxLength(10);
            entity.Property(e => e.PayGatewayKeyId).HasMaxLength(250);
            entity.Property(e => e.PayGatewaySecrateCode).HasMaxLength(50);
            entity.Property(e => e.SchoolCode).HasMaxLength(10);
            entity.Property(e => e.SchoolName).HasMaxLength(1000);
            entity.Property(e => e.SchoolNameOtherLang).HasMaxLength(1000);
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Staff_pkey");

            entity.Property(e => e.ColorCode).HasMaxLength(250);
            entity.Property(e => e.EmpNumber).HasMaxLength(10);
            entity.Property(e => e.Photo).HasMaxLength(225);
            entity.Property(e => e.Qualification).HasMaxLength(50);
            entity.Property(e => e.Salary).HasPrecision(19, 4);
        });

        modelBuilder.Entity<StaffAttendance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("StaffAttendance_pkey");

            entity.ToTable("StaffAttendance");

            entity.Property(e => e.AttendanceDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.EmployeeCode).HasMaxLength(250);
            entity.Property(e => e.SerialNumber).HasMaxLength(250);
        });

        modelBuilder.Entity<StaffPayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("StaffPayment_pkey");

            entity.ToTable("StaffPayment");

            entity.Property(e => e.CreateDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<StaffSalaryItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("StaffSalaryItem_pkey");

            entity.ToTable("StaffSalaryItem");

            entity.Property(e => e.Amount).HasPrecision(8, 2);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<StaffSalaryItemPaid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("StaffSalaryItemPaid_pkey");

            entity.ToTable("StaffSalaryItemPaid");

            entity.Property(e => e.Amount).HasPrecision(19, 4);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<Stage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Stage_pkey");

            entity.ToTable("Stage");

            entity.Property(e => e.ChargeAmt).HasPrecision(19, 4);
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.StageName).HasMaxLength(250);
        });

        modelBuilder.Entity<Stop>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Stop_pkey");

            entity.ToTable("Stop");

            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.StopName).HasMaxLength(250);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Student_pkey");

            entity.ToTable("Student");

            entity.Property(e => e.AadharNo).HasMaxLength(12);
            entity.Property(e => e.AdmissionNo).HasMaxLength(15);
            entity.Property(e => e.BhagyaLaxmiBondNo).HasMaxLength(50);
            entity.Property(e => e.Caste).HasMaxLength(1000);
            entity.Property(e => e.CreateDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.EarlyLateAdmissionReason).HasMaxLength(250);
            entity.Property(e => e.EnrollmentNo).HasMaxLength(500);
            entity.Property(e => e.FatherAadharNo).HasMaxLength(12);
            entity.Property(e => e.FatherCasteCertNo).HasMaxLength(50);
            entity.Property(e => e.FatherEmail).HasMaxLength(50);
            entity.Property(e => e.FatherName).HasMaxLength(50);
            entity.Property(e => e.FatherOccupation).HasMaxLength(50);
            entity.Property(e => e.FatherPhoneNo).HasMaxLength(10);
            entity.Property(e => e.FatherPhoto).HasMaxLength(250);
            entity.Property(e => e.Income).HasMaxLength(1000);
            entity.Property(e => e.IncomeCertificate).HasMaxLength(100);
            entity.Property(e => e.LastView).HasColumnType("timestamp without time zone");
            entity.Property(e => e.MotherAadharNo).HasMaxLength(12);
            entity.Property(e => e.MotherCasteCertNo).HasMaxLength(50);
            entity.Property(e => e.MotherEmail).HasMaxLength(50);
            entity.Property(e => e.MotherName).HasMaxLength(50);
            entity.Property(e => e.MotherOccupation).HasMaxLength(50);
            entity.Property(e => e.MotherPhoneNo).HasMaxLength(10);
            entity.Property(e => e.MotherPhoto).HasMaxLength(250);
            entity.Property(e => e.PenNumber).HasMaxLength(50);
            entity.Property(e => e.PlaceOfBirth).HasMaxLength(50);
            entity.Property(e => e.PrevSchoolAddress).HasMaxLength(250);
            entity.Property(e => e.PrevSchoolDiceCode).HasMaxLength(50);
            entity.Property(e => e.PrevSchoolName).HasMaxLength(1000);
            entity.Property(e => e.RationCardNumber).HasMaxLength(50);
            entity.Property(e => e.RegNo).HasMaxLength(50);
            entity.Property(e => e.StsOrRegNo).HasMaxLength(50);
            entity.Property(e => e.StudentCasteCertNo).HasMaxLength(50);
            entity.Property(e => e.StudentNo).HasMaxLength(100);
            entity.Property(e => e.StudentPhoto).HasMaxLength(250);
            entity.Property(e => e.TcissueDate).HasColumnName("TCIssueDate");
            entity.Property(e => e.TcnoOfDaysAttend).HasColumnName("TCNoOfDaysAttend");
            entity.Property(e => e.TcnoOfDaysLeaving).HasColumnName("TCNoOfDaysLeaving");
            entity.Property(e => e.Tcnumber).HasColumnName("TCNumber");
            entity.Property(e => e.TcqulToNextStd).HasColumnName("TCQulToNextStd");
            entity.Property(e => e.TcreceivedDate).HasColumnName("TCReceivedDate");
            entity.Property(e => e.TcscheduledCaste).HasColumnName("TCScheduledCaste");
            entity.Property(e => e.TransferLetterNo).HasMaxLength(50);
        });

        modelBuilder.Entity<StudentEnquiry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("StudentEnquiry_pkey");

            entity.ToTable("StudentEnquiry");

            entity.Property(e => e.AadharNo).HasMaxLength(12);
            entity.Property(e => e.Caste).HasMaxLength(1000);
            entity.Property(e => e.CreateDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.EarlyLateAdmissionReason).HasMaxLength(250);
            entity.Property(e => e.FatherAadharNo).HasMaxLength(12);
            entity.Property(e => e.FatherCasteCertNo).HasMaxLength(50);
            entity.Property(e => e.FatherEmail).HasMaxLength(50);
            entity.Property(e => e.FatherName).HasMaxLength(50);
            entity.Property(e => e.FatherPhoneNo).HasMaxLength(10);
            entity.Property(e => e.FatherPhoto).HasMaxLength(250);
            entity.Property(e => e.Income).HasMaxLength(1000);
            entity.Property(e => e.MotherAadharNo).HasMaxLength(12);
            entity.Property(e => e.MotherCasteCertNo).HasMaxLength(50);
            entity.Property(e => e.MotherEmail).HasMaxLength(50);
            entity.Property(e => e.MotherName).HasMaxLength(50);
            entity.Property(e => e.MotherPhoneNo).HasMaxLength(10);
            entity.Property(e => e.MotherPhoto).HasMaxLength(250);
            entity.Property(e => e.PlaceOfBirth).HasMaxLength(50);
            entity.Property(e => e.PrevSchoolAddress).HasMaxLength(250);
            entity.Property(e => e.PrevSchoolDiceCode).HasMaxLength(50);
            entity.Property(e => e.PrevSchoolName).HasMaxLength(250);
            entity.Property(e => e.RationCardNumber).HasMaxLength(50);
            entity.Property(e => e.StudentCasteCertNo).HasMaxLength(50);
            entity.Property(e => e.StudentPhoto).HasMaxLength(250);
        });

        modelBuilder.Entity<StudentFeeConcession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("StudentFeeConcession_pkey");

            entity.ToTable("StudentFeeConcession");

            entity.Property(e => e.Cencession).HasPrecision(19, 4);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<StudentPayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("StudentPayment_pkey");

            entity.ToTable("StudentPayment");

            entity.Property(e => e.Amount).HasPrecision(19, 4);
            entity.Property(e => e.Concession).HasPrecision(19, 4);
            entity.Property(e => e.Description).HasMaxLength(250);
        });

        modelBuilder.Entity<StudentPaymentReceipt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("StudentPaymentReceipt_pkey");

            entity.ToTable("StudentPaymentReceipt");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Subject_pkey");

            entity.ToTable("Subject");

            entity.Property(e => e.ColorCode).HasMaxLength(250);
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.SubjectCode).HasMaxLength(50);
            entity.Property(e => e.SubjectName).HasMaxLength(50);
        });

        modelBuilder.Entity<Sysdiagram>(entity =>
        {
            entity.HasKey(e => e.DiagramId).HasName("sysdiagrams_pkey");

            entity.ToTable("sysdiagrams");

            entity.Property(e => e.DiagramId).HasColumnName("diagram_id");
            entity.Property(e => e.Definition).HasColumnName("definition");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .HasColumnName("name");
            entity.Property(e => e.PrincipalId).HasColumnName("principal_id");
            entity.Property(e => e.Version).HasColumnName("version");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Teacher_pkey");

            entity.ToTable("Teacher");

            entity.Property(e => e.ColorCode).HasMaxLength(250);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.TeacherPhoto).HasMaxLength(225);
        });

        modelBuilder.Entity<TimeTable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("TimeTable_pkey");

            entity.ToTable("TimeTable");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<TransactionTable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("TransactionTable_pkey");

            entity.ToTable("TransactionTable");

            entity.Property(e => e.Amount).HasPrecision(19, 4);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(50);
            entity.Property(e => e.VoucherNo).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("User_pkey");

            entity.ToTable("User");

            entity.Property(e => e.AadhaarNo).HasMaxLength(12);
            entity.Property(e => e.BioMaxId).HasMaxLength(50);
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Email2).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.FormattedAddress).HasMaxLength(250);
            entity.Property(e => e.FormattedAddress1).HasMaxLength(250);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.MiddleName).HasMaxLength(50);
            entity.Property(e => e.MobileNo1).HasMaxLength(10);
            entity.Property(e => e.MobileNo2).HasMaxLength(10);
            entity.Property(e => e.MobilePin).HasColumnName("MobilePIN");
            entity.Property(e => e.PanNumber).HasMaxLength(10);
        });

        modelBuilder.Entity<UserEnquiry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("UserEnquiry_pkey");

            entity.ToTable("UserEnquiry");

            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.MiddleName).HasMaxLength(50);
            entity.Property(e => e.MobileNo1).HasMaxLength(10);
            entity.Property(e => e.MobileNo2).HasMaxLength(10);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("UserRole_pkey");

            entity.ToTable("UserRole");
        });

        modelBuilder.Entity<VFeeReceiptDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vFeeReceiptDetails");

            entity.Property(e => e.AmountPaid).HasPrecision(19, 4);
            entity.Property(e => e.ClassName).HasMaxLength(50);
            entity.Property(e => e.ConcessionApplied).HasPrecision(19, 4);
            entity.Property(e => e.FeeName).HasMaxLength(50);
            entity.Property(e => e.PaymentDescription).HasMaxLength(250);
            entity.Property(e => e.ReceiptDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<VStudentDashboardDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vStudentDashboardDetails");

            entity.Property(e => e.ClassName).HasMaxLength(50);
            entity.Property(e => e.FatherName).HasMaxLength(50);
            entity.Property(e => e.FatherPhoneNo).HasMaxLength(10);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.StudentNo).HasMaxLength(100);
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Vendor_pkey");

            entity.ToTable("Vendor");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.VendorName).HasMaxLength(1000);
        });

        modelBuilder.Entity<WeekDay>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("WeekDay_pkey");

            entity.ToTable("WeekDay");

            entity.Property(e => e.DayName).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<YearClass>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClass_pkey");

            entity.ToTable("YearClass");
        });

        modelBuilder.Entity<YearClassExam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassExam_pkey");

            entity.ToTable("YearClassExam");

            entity.Property(e => e.ExamEnd).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ExamMessage).HasMaxLength(500);
            entity.Property(e => e.ExamStart).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Weightage).HasPrecision(8, 2);
        });

        modelBuilder.Entity<YearClassExamSubject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassExamSubject_pkey");

            entity.ToTable("YearClassExamSubject");

            entity.Property(e => e.Discipline).HasMaxLength(10);
            entity.Property(e => e.ExamEnd).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ExamMarks).HasPrecision(6, 2);
            entity.Property(e => e.ExamStart).HasColumnType("timestamp without time zone");
            entity.Property(e => e.InternalMarks).HasPrecision(6, 2);
            entity.Property(e => e.NoteBookMaxMarks).HasPrecision(6, 2);
            entity.Property(e => e.PassingMarks).HasPrecision(6, 2);
            entity.Property(e => e.PresentDays).HasPrecision(6, 2);
            entity.Property(e => e.SeaMaxMarks).HasPrecision(6, 2);
            entity.Property(e => e.Weightage).HasPrecision(8, 2);
            entity.Property(e => e.WorkingDays).HasPrecision(6, 2);
        });

        modelBuilder.Entity<YearClassExamSubjectStudent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassExamSubjectStudent_pkey");

            entity.ToTable("YearClassExamSubjectStudent");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Discipline).HasMaxLength(10);
            entity.Property(e => e.ExamMarksAttained).HasPrecision(6, 2);
            entity.Property(e => e.Grade).HasMaxLength(10);
            entity.Property(e => e.InternalMarksAttained).HasPrecision(6, 2);
            entity.Property(e => e.NoteBook).HasPrecision(6, 2);
            entity.Property(e => e.Percentage).HasPrecision(5, 2);
            entity.Property(e => e.PresentDays).HasPrecision(6, 2);
            entity.Property(e => e.Remarks).HasMaxLength(1000);
            entity.Property(e => e.Sea).HasPrecision(6, 2);
            entity.Property(e => e.WorkingDays).HasPrecision(6, 2);
        });

        modelBuilder.Entity<YearClassFee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassFee_pkey");

            entity.ToTable("YearClassFee");

            entity.Property(e => e.ChargedAmount).HasPrecision(19, 4);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<YearClassItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassItem_pkey");

            entity.ToTable("YearClassItem");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Quantity).HasPrecision(6, 2);
        });

        modelBuilder.Entity<YearClassStudent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassStudent_pkey");

            entity.ToTable("YearClassStudent");

            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ExamRollNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<YearClassStudentItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassStudentItem_pkey");

            entity.ToTable("YearClassStudentItem");

            entity.Property(e => e.Amount).HasPrecision(19, 4);
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Quantity).HasPrecision(6, 2);
            entity.Property(e => e.SaleDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<YearClassStudentNonRegularFee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassStudentNonRegularFee_pkey");

            entity.ToTable("YearClassStudentNonRegularFee");
        });

        modelBuilder.Entity<YearClassStudentOtherFee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassStudentOtherFee_pkey");

            entity.ToTable("YearClassStudentOtherFee");

            entity.Property(e => e.Amount).HasPrecision(19, 4);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<YearClassSubject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassSubject_pkey");

            entity.ToTable("YearClassSubject");
        });

        modelBuilder.Entity<YearClassSubjectTeacher>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("YearClassSubjectTeacher_pkey");

            entity.ToTable("YearClassSubjectTeacher");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
