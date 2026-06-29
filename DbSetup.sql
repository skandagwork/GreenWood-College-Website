-- ==========================================
-- CollegeDb Setup Script
-- Creates all tables, views, functions, stored procedures, triggers, and seed data.
-- ==========================================

USE master;
GO

IF DB_ID('CollegeDb') IS NOT NULL
BEGIN
    ALTER DATABASE CollegeDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CollegeDb;
END
GO

CREATE DATABASE CollegeDb;
GO

USE CollegeDb;
GO

-- ==========================================
-- 1. Create Tables (PKs defined, FKs added at the end to avoid dependency errors)
-- ==========================================

CREATE TABLE AcademicYear (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearName varchar(50),
    Description varchar(250),
    StartDate date,
    EndDate date,
    Active bit,
    SortOrder int,
    PreviousYearId int,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE AccountHead (
    Id int IDENTITY(1,1) PRIMARY KEY,
    AccountName nvarchar(50),
    ShortDescription nvarchar(250),
    LongDescription nvarchar(250),
    ParentAccId int,
    AccGrpCode char(2),
    AccSubGrpCode char(3),
    AccTranTypeId int,
    DisplayOrder int,
    ProfitLossId int,
    BalanceSheetId int,
    LongDescriptionNoUniCode nvarchar(250)
);

CREATE TABLE Address (
    Id int IDENTITY(1,1) PRIMARY KEY,
    HouseNo varchar(50),
    StreetName varchar(1000),
    LocationOrVillage varchar(100),
    Hobli varchar(50),
    SubDistOrTq varchar(50),
    District varchar(50),
    State varchar(50),
    PinCode varchar(6),
    CreatedBy varchar(50),
    CreatedDate datetime
);

CREATE TABLE AddressEnquiry (
    Id int IDENTITY(1,1) PRIMARY KEY,
    HouseNo varchar(50),
    StreetName varchar(8000),
    LocationOrVillage varchar(8000),
    Hobli varchar(50),
    SubDistOrTq varchar(50),
    District varchar(50),
    State varchar(50),
    PinCode varchar(6),
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE AppConfigVal (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ConfigKey varchar(50),
    Description nvarchar(1000),
    ValString nvarchar(1000),
    ValInt int,
    ValDecimal decimal(8,2),
    ValMoney money,
    ValDate datetime,
    ValBool bit
);

CREATE TABLE AppDefault (
    Id int IDENTITY(1,1) PRIMARY KEY,
    TableName varchar(50),
    ColumnName varchar(50),
    DefaultValue nvarchar(250)
);

CREATE TABLE AppEnum (
    Id int IDENTITY(1,1) PRIMARY KEY,
    GroupName varchar(50),
    DisplayValue varchar(50),
    Description varchar(250),
    SortOrder int,
    Active bit,
    ValueCode varchar(20)
);

CREATE TABLE Assignment (
    Id int IDENTITY(1,1) PRIMARY KEY,
    TeacherId int,
    YearClassSubjectId int,
    Title varchar(100),
    Description nchar(1000),
    FilePath varchar(250),
    MaxMarks int,
    Active bit,
    CreatedBy int,
    CreatedDate datetime,
    AssignmentDate datetime
);

CREATE TABLE AssignmentSubmission (
    Id int IDENTITY(1,1) PRIMARY KEY,
    StudentId int,
    AssignmentId int,
    FilePath varchar(250),
    Status int,
    Marks int,
    Grade int,
    Remarks varchar(500),
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE Attendance (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassStudentId int,
    AttendanceDate datetime,
    Present bit,
    EmployeeCode varchar(250),
    SerialNumber varchar(250),
    Description varchar(250),
    CreatedBy int,
    CreatedDate datetime,
    MessegeSend bit
);

CREATE TABLE BalanceSheet (
    Id int IDENTITY(1,1) PRIMARY KEY,
    GroupName nvarchar(250),
    GroupNameOtherLang nvarchar(250),
    BsGrpCode varchar(3),
    Liability bit,
    Asset bit,
    SortOrder int,
    GroupNameOtherLangNoUniCode nvarchar(250)
);

CREATE TABLE Bank (
    Id int IDENTITY(1,1) PRIMARY KEY,
    BankName varchar(50),
    AccountNo varchar(25),
    IfscCode varchar(25),
    Branch varchar(50),
    BankAddress varchar(250)
);

CREATE TABLE BankTransaction (
    Id int IDENTITY(1,1) PRIMARY KEY,
    OrgAccountId int,
    TransactionDate datetime,
    Amount money,
    TransactionTypeId int,
    PaymentMethodId int,
    ReferenceNumber nvarchar(50),
    Description nvarchar(250),
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE Book (
    Id int IDENTITY(1,1) PRIMARY KEY,
    LibraryId int,
    BookName nvarchar(1000),
    BookNumber int,
    Author varchar(250),
    Price money,
    PublishDate date,
    Quantity decimal(6,2),
    Description varchar(1000),
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE BookIssue (
    Id int IDENTITY(1,1) PRIMARY KEY,
    LibraryId int,
    BookId int,
    YearClassStudentId int,
    StaffId int,
    LibraryCardNumber nvarchar(50),
    IssueDate date,
    DueDate date,
    Description nvarchar(1000),
    CreatedBy int,
    CreatedDate datetime,
    Status bit
);

CREATE TABLE BookReturn (
    Id int IDENTITY(1,1) PRIMARY KEY,
    BookIssueId int,
    AppEnumId int,
    ReturnDate date,
    PenaltyAmount money,
    TransactionId int,
    Description nvarchar(1000),
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE Building (
    Id int IDENTITY(1,1) PRIMARY KEY,
    BuildingName nvarchar(250),
    Description nvarchar(1000)
);

CREATE TABLE BuildingFloor (
    Id int IDENTITY(1,1) PRIMARY KEY,
    BuildingId int,
    FloorId int
);

CREATE TABLE Bus (
    Id int IDENTITY(1,1) PRIMARY KEY,
    BusRegNo nvarchar(150),
    Make nvarchar(50),
    Model varchar(10),
    PurchaseDate date,
    PurchaseAmount money,
    GpsTracking bit,
    CcCamera bit,
    AirConditioner bit,
    TrackingUrl varchar(250)
);

CREATE TABLE Chapter (
    Id int IDENTITY(1,1) PRIMARY KEY,
    SubjectId int,
    ChapterNo varchar(15),
    ChapterTitle varchar(50),
    Description varchar(250),
    Active bit,
    CreatedBy int,
    CreatedDate date
);

CREATE TABLE ClassStd (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ClassNumber int,
    ClassName varchar(50),
    Location varchar(50),
    StsNumber varchar(10),
    ColorCode varchar(250),
    LastView datetime,
    SortOrder int
);

CREATE TABLE DailyDiary (
    Id int IDENTITY(1,1) PRIMARY KEY,
    StaffId int,
    DairyDate datetime,
    Description nchar(1000),
    YearClassSubjectId int
);

CREATE TABLE Document (
    Id int IDENTITY(1,1) PRIMARY KEY,
    DocumentName nvarchar(50),
    Description nvarchar(250),
    FilePath varchar(250),
    Active bit
);

CREATE TABLE EditHistory (
    Id int IDENTITY(1,1) PRIMARY KEY,
    EditId int,
    AppModuleId int,
    Reason nvarchar(4000),
    EditedBy int,
    EditedDate datetime
);

CREATE TABLE Elective (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ElectiveGroupId int,
    ElectiveName nvarchar(1000),
    Description nvarchar(1000),
    SortOrder int,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE ElectiveGroup (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ElectiveGroupName nchar(250),
    Description nchar(250),
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE ElectiveSubject (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ElectiveId int,
    SubjectId int
);

CREATE TABLE Exam (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ExamName varchar(50),
    Description varchar(250)
);

CREATE TABLE ExamGrade (
    Id int IDENTITY(1,1) PRIMARY KEY,
    GradName nvarchar(50),
    GradLevel int,
    WeightFrom decimal(6,2),
    WeightTo decimal(6,2),
    Active bit,
    FinalResult nvarchar(250)
);

CREATE TABLE FeeMaster (
    Id int IDENTITY(1,1) PRIMARY KEY,
    FeeName nvarchar(50),
    FeeDescription varchar(250),
    ReceiptId int,
    SortOrder int,
    FeeCode char(3),
    FeeSubCode char(3),
    Active bit
);

CREATE TABLE FinanceAccount (
    Id int IDENTITY(1,1) PRIMARY KEY,
    AccountHead varchar(50),
    Description varchar(250),
    Active bit,
    ParentAccountId int,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE FinancialYear (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearName varchar(50),
    Description varchar(250),
    StartDate date,
    EndDate date,
    PerviousYearId int,
    Finalized bit,
    DisplayOrder int,
    Display bit,
    Active bit,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE FinancialYearBalance (
    Id int IDENTITY(1,1) PRIMARY KEY,
    FinancialYearId int,
    AccountHeadId int,
    ReceiptOpenBal money,
    ReceiptCloseBal money,
    PaymentOpenBal money,
    PaymentCloseBal money,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE Floor (
    Id int IDENTITY(1,1) PRIMARY KEY,
    FloorName nvarchar(250),
    Description nvarchar(1000)
);

CREATE TABLE House (
    Id int IDENTITY(1,1) PRIMARY KEY,
    HouseNumber int,
    HouseName varchar(100),
    HouseDescription varchar(100)
);

CREATE TABLE IdCardConfigVal (
    Id int IDENTITY(1,1) PRIMARY KEY,
    TrustName varchar(250),
    HeadBackgroundColor varchar(250),
    Logo bit,
    TopBanner bit,
    CurrentYear bit,
    IdTitle varchar(150),
    CandidatePhotoLeftSide bit,
    CandidatePhotoRightSide bit,
    CandidateNameColor varchar(50),
    SignName varchar(250),
    BottomBackground1 varchar(150),
    BottomBackground2 varchar(150),
    Website varchar(3000),
    CandidateAadharNo bit,
    CandidateMobileNo bit,
    FatherName bit,
    MotherName bit,
    DateOfBirth bit,
    PlaceOfBirth bit,
    RollNo bit,
    CandidateEmail bit,
    BloodGroup bit,
    QrCode bit,
    ShowTaluka bit,
    ShowDist bit,
    STSNumber bit,
    CandidateGender bit
);

CREATE TABLE Item (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ItemName varchar(100),
    Description varchar(250),
    Price money,
    MinPrice money,
    MaxPrice money,
    UnitId int,
    GstSlabId int,
    SaleItem bit,
    PurchaseItem bit,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE ItemPrice (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ItemId int,
    Price money,
    MinPrice money,
    MaxPrice money,
    StartDate date,
    EndDate date,
    Active bit
);

CREATE TABLE Library (
    Id int IDENTITY(1,1) PRIMARY KEY,
    LibraryName varchar(1000),
    LibraryNumber nvarchar(250),
    Location nvarchar(1000),
    Status bit,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE LoginUser (
    Id int IDENTITY(1,1) PRIMARY KEY,
    UserId int,
    UserName varchar(50),
    Password varchar(1000),
    Active bit,
    PasswordSalt varchar(1000)
);

CREATE TABLE LoginUserSchool (
    Id int IDENTITY(1,1) PRIMARY KEY,
    LoginUserId int,
    SchoolId int,
    Active bit,
    CreatedDate datetime,
    CreatedBy int,
    IsDefault bit
);

CREATE TABLE Message (
    Id int IDENTITY(1,1) PRIMARY KEY,
    UserId int,
    UserMessage nvarchar(1000),
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE MessageTemplate (
    Id int IDENTITY(1,1) PRIMARY KEY,
    TemplateName varchar(250),
    TemplateFormat nvarchar(1000),
    Var1Length int,
    Var2Length int,
    Var3Length int
);

CREATE TABLE MvcAction (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ActionName varchar(50)
);

CREATE TABLE MvcController (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ControllerName varchar(50)
);

CREATE TABLE OnlinePayment (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassStudentId int,
    OrderId varchar(100),
    OrderDate datetime,
    Amount decimal(8,2),
    PaymentId varchar(100),
    PaymentDate datetime,
    PaymentMethod varchar(250),
    ReferenceNumber nvarchar(250),
    Email nvarchar(100),
    PhoneNumber varchar(15),
    Paid bit,
    CreatedBy varchar(20),
    CreatedDate datetime,
    Applied bit
);

CREATE TABLE OrgAccount (
    Id int IDENTITY(1,1) PRIMARY KEY,
    BankId int,
    AccountHeadId int,
    StartDate date,
    EndDate date,
    Balance money,
    Active bit
);

CREATE TABLE OrgEvent (
    Id int IDENTITY(1,1) PRIMARY KEY,
    EventName nvarchar(250),
    Description nvarchar(1000),
    StartDate datetime,
    EndDate datetime,
    ShowOnDashboard bit,
    Active bit,
    CreatedBy int,
    CreatedDate datetime,
    EventTypeId int,
    Paid bit
);

CREATE TABLE OrgInfo (
    Id int IDENTITY(1,1) PRIMARY KEY,
    OrgName nvarchar(250),
    OrgShortName nvarchar(50),
    StartDate date,
    AddressId int,
    Phone1 varchar(15),
    Phone2 varchar(15),
    Email varchar(50),
    Website varchar(50),
    LogoPath varchar(1000),
    BannerPath varchar(1000),
    AppOrgInfoId int,
    AppSchoolId int
);

CREATE TABLE PeriodTime (
    Id int IDENTITY(1,1) PRIMARY KEY,
    PeriodName nvarchar(250),
    Description nvarchar(1000),
    PeriodStartTime time,
    PeriodEndTime time,
    SortOrder int
);

CREATE TABLE ProfitLoss (
    Id int IDENTITY(1,1) PRIMARY KEY,
    GroupName nvarchar(250),
    GroupNameOtherLang nvarchar(250),
    Expenditure bit,
    Income bit,
    SortOrder int,
    GroupNameOtherLanguNoUniCode nvarchar(250)
);

CREATE TABLE Purchase (
    Id int IDENTITY(1,1) PRIMARY KEY,
    VendorId int,
    PurchaseDate date,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE PurchaseItem (
    Id int IDENTITY(1,1) PRIMARY KEY,
    PurchaseId int,
    ItemId int,
    Price money,
    Quantity decimal(6,2),
    UnitId int,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE Question (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ClassId int,
    SubjectId int
);

CREATE TABLE ReceiptMaster (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ReceiptName nvarchar(50),
    Description nvarchar(1000),
    ReceiptCode int,
    ReceiptDisplay nvarchar(50),
    NumberOfCopy int,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE Role (
    Id int IDENTITY(1,1) PRIMARY KEY,
    RoleName nvarchar(50),
    RoleCode varchar(10),
    Description nvarchar(250)
);

CREATE TABLE RolePermission (
    Id int IDENTITY(1,1) PRIMARY KEY,
    RoleId int,
    ControllerId int,
    ActionId int,
    Active bit
);

CREATE TABLE Room (
    Id int IDENTITY(1,1) PRIMARY KEY,
    BuildingFloorId int,
    RoomNameOrNum nvarchar(250),
    Description nvarchar(1000),
    RoomSize int,
    RoomType int,
    AirCondition bit,
    WiFi bit,
    Television bit,
    ChargeAmt money
);

CREATE TABLE Route (
    Id int IDENTITY(1,1) PRIMARY KEY,
    RouteNumber nvarchar(50),
    Description nvarchar(250),
    BusId int,
    DriverId int,
    CoordinatorId int
);

CREATE TABLE RouteStop (
    Id int IDENTITY(1,1) PRIMARY KEY,
    RouteId int,
    StopId int,
    PIckupTime time,
    DropTime time,
    Description nvarchar(250)
);

CREATE TABLE Salary (
    Id int IDENTITY(1,1) PRIMARY KEY,
    TransactionId int,
    Year int,
    Month int,
    Description varchar(250),
    CreatedBy int,
    CreatedDate datetime,
    StaffId int
);

CREATE TABLE SalaryItem (
    Id int IDENTITY(1,1) PRIMARY KEY,
    SalaryItemName nvarchar(250),
    Description nvarchar(1000),
    Earning bit,
    Deduction bit,
    PercentOf int,
    Percentage decimal(6,2),
    Active bit,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE Sale (
    Id int IDENTITY(1,1) PRIMARY KEY,
    CustomerId int,
    InvoiceNo int,
    SaleDate datetime,
    SubTotal money,
    SgstTotal money,
    CgstTotal money,
    DiscountPercentage decimal(4,2),
    DiscountAmount money,
    TotalAmount money,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE SaleItem (
    Id int IDENTITY(1,1) PRIMARY KEY,
    SaleId int,
    ItemId int,
    Price money,
    Quantity decimal(6,2),
    UnitId int,
    Amount money,
    GST money,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE School (
    Id int IDENTITY(1,1) PRIMARY KEY,
    SchoolCode varchar(10),
    SchoolName nvarchar(1000),
    SchoolNameOtherLang nvarchar(1000),
    Description nvarchar(1000),
    LogoPath varchar(1000),
    AddressId int,
    BannerPath varchar(1000),
    MobileNo1 varchar(10),
    MobileNo2 varchar(10),
    HeadSign1 nvarchar(1000),
    HeadSign2 nvarchar(1000),
    AppOrgInfoId int,
    AppSchoolId int,
    ActiveAcademicYearId int,
    DiseCode nvarchar(250),
    PayGatewayKeyId nvarchar(250),
    PayGatewaySecrateCode varchar(50),
    Medium varchar(10)
);

CREATE TABLE Staff (
    Id int IDENTITY(1,1) PRIMARY KEY,
    UserId int,
    RoleId int,
    StartDate date,
    EndDate date,
    Salary money,
    HistoryId int,
    Active bit,
    EmpNumber nvarchar(10),
    Qualification varchar(50),
    Photo varchar(225),
    ColorCode varchar(250),
    BankId int,
    StaffTypeId int,
    StaffGrade int
);

CREATE TABLE StaffAttendance (
    Id int IDENTITY(1,1) PRIMARY KEY,
    StaffId int,
    AttendanceDate datetime,
    Present bit,
    Description varchar(250),
    EmployeeCode varchar(250),
    SerialNumber varchar(250),
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE StaffPayment (
    Id int IDENTITY(1,1) PRIMARY KEY,
    AccountHeadId int,
    YearId int,
    StaffId int,
    TransactionId int,
    Description nvarchar(1000),
    StartDate date,
    EndDate date,
    CreatedBy int,
    CreateDate datetime
);

CREATE TABLE StaffSalaryItem (
    Id int IDENTITY(1,1) PRIMARY KEY,
    StaffId int,
    SalaryItemId int,
    Amount decimal(8,2),
    Active bit,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE StaffSalaryItemPaid (
    Id int IDENTITY(1,1) PRIMARY KEY,
    StaffPaymentId int,
    SalaryItemId int,
    Amount money,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE Stage (
    Id int IDENTITY(1,1) PRIMARY KEY,
    StageName nvarchar(250),
    Description nvarchar(250),
    ChargeAmt money
);

CREATE TABLE Stop (
    Id int IDENTITY(1,1) PRIMARY KEY,
    StageId int,
    StopName nvarchar(250),
    Description nvarchar(250),
    SortOrder int
);

CREATE TABLE Student (
    Id int IDENTITY(1,1) PRIMARY KEY,
    UserId int,
    StudentNo varchar(100),
    StsOrRegNo varchar(50),
    RegNo varchar(50),
    AdmissionDate date,
    FatherName varchar(50),
    MotherName varchar(50),
    PlaceOfBirth varchar(50),
    AadharNo varchar(12),
    StudentPhoto varchar(250),
    FatherAadharNo varchar(12),
    MotherAadharNo varchar(12),
    FatherPhoneNo varchar(10),
    MotherPhoneNo varchar(10),
    FatherEmail varchar(50),
    MotherEmail varchar(50),
    FatherPhoto varchar(250),
    MotherPhoto varchar(250),
    MotherTongue int,
    TeachingMedium int,
    CasteCategory int,
    FatherCaste int,
    MotherCaste int,
    StudentCasteCertNo varchar(50),
    FatherCasteCertNo varchar(50),
    MotherCasteCertNo varchar(50),
    BplCardHolder bit,
    RationCardNumber varchar(50),
    BhagyaLaxmiBondNo varchar(50),
    SpecialNeed int,
    ExploitGroup int,
    PrevSchoolInfoExists bit,
    PrevSchoolName varchar(1000),
    PrevSyllabus int,
    TransferLetterNo varchar(50),
    TransferLetterDate date,
    PrevSchoolDiceCode varchar(50),
    PrevSchoolCategory int,
    PrevSchoolAddress varchar(250),
    EarlyLateAdmissionReason varchar(250),
    AppEnums int,
    Active bit,
    CreateDate datetime,
    CreatedBy int,
    SchoolId int,
    Caste varchar(1000),
    StatusId int,
    AdmssionFor int,
    Income varchar(1000),
    Relegion int,
    ClassStdId int,
    EnrollmentNo nvarchar(500),
    FatherOccupation varchar(50),
    MotherOccupation varchar(50),
    IncomeCertificate varchar(100),
    PenNumber varchar(50),
    LastView datetime,
    AdmissionNo varchar(15),
    TCNumber int,
    TCScheduledCaste bit,
    TCQulToNextStd bit,
    TCNoOfDaysLeaving int,
    TCNoOfDaysAttend int,
    TCReceivedDate date,
    TCIssueDate date
);

CREATE TABLE StudentEnquiry (
    Id int IDENTITY(1,1) PRIMARY KEY,
    UserEnquiryId int,
    EnquiryDate date,
    FatherName varchar(50),
    MotherName varchar(50),
    PlaceOfBirth varchar(50),
    AadharNo varchar(12),
    StudentPhoto varchar(250),
    FatherAadharNo varchar(12),
    MotherAadharNo varchar(12),
    FatherPhoneNo varchar(10),
    MotherPhoneNo varchar(10),
    FatherEmail varchar(50),
    MotherEmail varchar(50),
    FatherPhoto varchar(250),
    MotherPhoto varchar(250),
    MotherTongue int,
    TeachingMedium int,
    CasteCategory int,
    FatherCaste int,
    MotherCaste int,
    SpecialNeed int,
    ExploitGroup int,
    PrevSchoolInfoExists bit,
    PrevSchoolName varchar(250),
    PrevSyllabus int,
    PrevSchoolDiceCode varchar(50),
    PrevSchoolCategory int,
    PrevSchoolAddress varchar(250),
    EarlyLateAdmissionReason varchar(250),
    Active bit,
    CreateDate datetime,
    CreatedBy int,
    SchoolId int,
    Caste varchar(1000),
    StatusId int,
    AdmssionFor int,
    Income varchar(1000),
    Relegion int,
    ClassStdId int,
    StudentCasteCertNo varchar(50),
    FatherCasteCertNo varchar(50),
    MotherCasteCertNo varchar(50),
    BplCardHolder bit,
    RationCardNumber varchar(50)
);

CREATE TABLE StudentFeeConcession (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassStudentId int,
    YearClassFeeId int,
    Cencession money,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE StudentPayment (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassStudentId int,
    YearClassFeeId int,
    Amount money,
    TransactionId int,
    Description varchar(250),
    Concession money,
    StudentPaymentReceiptId int
);

CREATE TABLE StudentPaymentReceipt (
    Id int IDENTITY(1,1) PRIMARY KEY,
    StudentPaymentId int,
    ReceiptMasterId int,
    ReceiptNumber int,
    YearClassStudentId int,
    TransactionId int,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE Subject (
    Id int IDENTITY(1,1) PRIMARY KEY,
    SubjectName varchar(50),
    Description varchar(250),
    Active bit,
    ColorCode varchar(250),
    SubjectCode nvarchar(50),
    MarksCardSectionId int,
    SortOrder int
);

CREATE TABLE sysdiagrams (
    name sysname NOT NULL,
    principal_id int NOT NULL,
    diagram_id int IDENTITY(1,1) PRIMARY KEY,
    version int,
    definition varbinary(max)
);

CREATE TABLE Teacher (
    Id int IDENTITY(1,1) PRIMARY KEY,
    UserId int,
    StartDate date,
    EndDate date,
    CreatedDate datetime,
    CreatedBy int,
    TeacherPhoto varchar(225),
    ColorCode varchar(250),
    StaffId int
);

CREATE TABLE TimeTable (
    Id int IDENTITY(1,1) PRIMARY KEY,
    PeriodTimeId int,
    YearClassSubjectTeacherId int,
    Description nvarchar(1000),
    CreatedBy int,
    CreatedDate datetime,
    WeekDayId int
);

CREATE TABLE TransactionTable ( -- renamed from Transaction to avoid SQL keywords issue
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassStudentId int,
    StaffId int,
    AccountHeadId int,
    TransactionDate date,
    VoucherNo nvarchar(50),
    Amount money,
    TransactionTypeId int,
    ModTransactionTypeId int,
    PaymentMethodId int,
    ReferenceNumber nvarchar(50),
    Description nvarchar(250),
    CreatedBy int,
    CreatedDate datetime,
    OrgAccountId int,
    TranReferId int,
    InvoiceNo int
);

CREATE TABLE [User] (
    Id int IDENTITY(1,1) PRIMARY KEY,
    FirstName varchar(50),
    MiddleName varchar(50),
    LastName varchar(50),
    DOB date,
    Gender int,
    AddressId int,
    MobileNo1 varchar(10),
    MobileNo2 varchar(10),
    Email varchar(100),
    Active bit,
    HistoryId int,
    CreatedBy varchar(50),
    CreatedDate date,
    FormattedAddress nvarchar(250),
    FormattedAddress1 nvarchar(250),
    PermAddressId int,
    TempAddressId int,
    AadhaarNo varchar(12),
    PanNumber varchar(10),
    Email2 varchar(100),
    BioMaxId varchar(50),
    BloodGroup int,
    MobilePIN int,
    BioMaxPush int
);

CREATE TABLE UserEnquiry (
    Id int IDENTITY(1,1) PRIMARY KEY,
    FirstName varchar(50),
    MiddleName varchar(50),
    LastName varchar(50),
    DOB date,
    Gender int,
    AddressEnquiryId int,
    MobileNo1 varchar(10),
    MobileNo2 varchar(10),
    Email varchar(100),
    CreatedBy varchar(50),
    CreatedDate datetime,
    Active bit
);

CREATE TABLE UserRole (
    Id int IDENTITY(1,1) PRIMARY KEY,
    LoginUserId int,
    RoleId int,
    Active bit
);

CREATE TABLE Vendor (
    Id int IDENTITY(1,1) PRIMARY KEY,
    VendorName nvarchar(1000),
    ContactPerasonId int,
    Favorite bit,
    Active bit,
    Createdby int,
    CreatedDate datetime
);

CREATE TABLE WeekDay (
    Id int IDENTITY(1,1) PRIMARY KEY,
    DayName nvarchar(50),
    Description nvarchar(1000)
);

CREATE TABLE YearClass (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearId int,
    SchoolId int,
    ClassId int
);

CREATE TABLE YearClassExam (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassId int,
    ExamId int,
    ExamStart datetime,
    ExamEnd datetime,
    Published bit,
    ExamMessage varchar(500),
    Weightage decimal(8,2)
);

CREATE TABLE YearClassExamSubject (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassExamId int,
    YearClassSubjectId int,
    ExamStart datetime,
    ExamEnd datetime,
    Status bit,
    InternalMarks decimal(6,2),
    NoteBookMaxMarks decimal(6,2),
    SeaMaxMarks decimal(6,2),
    ExamMarks decimal(6,2),
    PassingMarks decimal(6,2),
    Weightage decimal(8,2),
    PresentDays decimal(6,2),
    WorkingDays decimal(6,2),
    Discipline nvarchar(10)
);

CREATE TABLE YearClassExamSubjectStudent (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassStudentId int,
    YearClassExamSubjectId int,
    Grade varchar(10),
    Percentage numeric(5,2),
    CreatedBy int,
    CreatedDate datetime,
    NoteBook decimal(6,2),
    Sea decimal(6,2),
    InternalMarksAttained decimal(6,2),
    ExamMarksAttained decimal(6,2),
    PresentDays decimal(6,2),
    WorkingDays decimal(6,2),
    Discipline nvarchar(10),
    Remarks nvarchar(1000),
    IsAbsent bit
);

CREATE TABLE YearClassFee (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassId int,
    FeeId int,
    ChargedAmount money,
    CreatedBy int,
    CreatedDate datetime,
    UpdatedBy int,
    UpdatedDate datetime,
    AllowConcession bit,
    FeeType int
);

CREATE TABLE YearClassItem (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassId int,
    ItemId int,
    Quantity decimal(6,2),
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE YearClassStudent (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassId int,
    StudentId int,
    RollNo int,
    HostelRoomId int,
    StopId int,
    StatusId int,
    HouseId int,
    CreatedBy int,
    CreatedDate datetime,
    Combination int,
    StageId int,
    DropStopId int,
    ExamRollNumber varchar(50)
);

CREATE TABLE YearClassStudentItem (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassStudentId int,
    YearClassItemId int,
    Quantity decimal(6,2),
    Amount money,
    SaleDate datetime,
    CreatedBy int,
    CreatedDate datetime
);

CREATE TABLE YearClassStudentNonRegularFee (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassStudentId int,
    YearClassFeeId int
);

CREATE TABLE YearClassStudentOtherFee (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassStudentId int,
    YearClassFeeId int,
    Amount money,
    Description nvarchar(500)
);

CREATE TABLE YearClassSubject (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassId int,
    SubjectId int
);

CREATE TABLE YearClassSubjectTeacher (
    Id int IDENTITY(1,1) PRIMARY KEY,
    YearClassSubjectId int,
    TeacherId int,
    IsClassTeacher bit,
    Active bit,
    StartDate date,
    EndDate date
);
GO

-- ==========================================
-- 2. Create Views, Functions, Stored Procedures, and Triggers
-- ==========================================

-- Function: Calculate student's total paid fees
CREATE FUNCTION dbo.fn_GetStudentTotalPaidFee (
    @YearClassStudentId int
)
RETURNS money
AS
BEGIN
    DECLARE @TotalPaid money = 0;
    SELECT @TotalPaid = ISNULL(SUM(Amount), 0)
    FROM StudentPayment
    WHERE YearClassStudentId = @YearClassStudentId;
    RETURN @TotalPaid;
END;
GO

-- Function: Calculate student's fee balance
CREATE FUNCTION dbo.fn_GetStudentFeeBalance (
    @YearClassStudentId int
)
RETURNS money
AS
BEGIN
    DECLARE @TotalCharged money = 0;
    DECLARE @TotalConcession money = 0;
    DECLARE @TotalPaid money = 0;
    DECLARE @YearClassId int = 0;

    -- Get the student's YearClassId
    SELECT @YearClassId = YearClassId 
    FROM YearClassStudent 
    WHERE Id = @YearClassStudentId;

    -- Sum standard charged fees
    SELECT @TotalCharged = ISNULL(SUM(ChargedAmount), 0)
    FROM YearClassFee
    WHERE YearClassId = @YearClassId;

    -- Sum concessions
    SELECT @TotalConcession = ISNULL(SUM(Cencession), 0)
    FROM StudentFeeConcession
    WHERE YearClassStudentId = @YearClassStudentId;

    -- Get paid fees
    SET @TotalPaid = dbo.fn_GetStudentTotalPaidFee(@YearClassStudentId);

    RETURN (@TotalCharged - @TotalConcession - @TotalPaid);
END;
GO

-- View: Student Dashboard Details
CREATE VIEW dbo.vStudentDashboardDetails AS
SELECT 
    ycs.Id AS YearClassStudentId,
    s.Id AS StudentId,
    s.StudentNo,
    u.FirstName,
    u.LastName,
    u.Gender,
    c.ClassName,
    c.ClassNumber,
    ycs.RollNo,
    s.FatherName,
    s.FatherPhoneNo,
    dbo.fn_GetStudentTotalPaidFee(ycs.Id) AS PaidAmount,
    dbo.fn_GetStudentFeeBalance(ycs.Id) AS BalanceAmount,
    s.Active
FROM YearClassStudent ycs
INNER JOIN Student s ON ycs.StudentId = s.Id
INNER JOIN [User] u ON s.UserId = u.Id
INNER JOIN YearClass yc ON ycs.YearClassId = yc.Id
INNER JOIN ClassStd c ON yc.ClassId = c.Id;
GO

-- View: Printable Fee Receipt View
CREATE VIEW dbo.vFeeReceiptDetails AS
SELECT 
    receipt.Id AS ReceiptId,
    receipt.ReceiptNumber,
    receipt.CreatedDate AS ReceiptDate,
    ycs.Id AS YearClassStudentId,
    u.FirstName + ' ' + u.LastName AS StudentName,
    c.ClassName,
    fee.FeeName,
    payment.Amount AS AmountPaid,
    payment.Concession AS ConcessionApplied,
    payment.Description AS PaymentDescription
FROM StudentPaymentReceipt receipt
INNER JOIN StudentPayment payment ON receipt.StudentPaymentId = payment.Id
INNER JOIN YearClassStudent ycs ON receipt.YearClassStudentId = ycs.Id
INNER JOIN Student s ON ycs.StudentId = s.Id
INNER JOIN [User] u ON s.UserId = u.Id
INNER JOIN YearClass yc ON ycs.YearClassId = yc.Id
INNER JOIN ClassStd c ON yc.ClassId = c.Id
INNER JOIN YearClassFee ycf ON payment.YearClassFeeId = ycf.Id
INNER JOIN FeeMaster fee ON ycf.FeeId = fee.Id;
GO

-- Stored Procedure: Register Student (Transaction)
CREATE PROCEDURE dbo.sp_RegisterStudent
    @FirstName varchar(50),
    @LastName varchar(50),
    @DOB date,
    @Gender int,
    @MobileNo1 varchar(10),
    @Email varchar(100),
    @FatherName varchar(50),
    @FatherPhoneNo varchar(10),
    @ClassStdId int,
    @AcademicYearId int,
    @SchoolId int,
    @NewStudentId int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        -- 1. Create Address record
        DECLARE @AddressId int;
        INSERT INTO Address (HouseNo, StreetName, LocationOrVillage, State, PinCode, CreatedDate)
        VALUES ('--', 'College Road', 'City Campus', 'Karnataka', '560001', GETDATE());
        SET @AddressId = SCOPE_IDENTITY();

        -- 2. Create User record
        DECLARE @UserId int;
        INSERT INTO [User] (FirstName, LastName, DOB, Gender, AddressId, MobileNo1, Email, Active, CreatedDate)
        VALUES (@FirstName, @LastName, @DOB, @Gender, @AddressId, @MobileNo1, @Email, 1, GETDATE());
        SET @UserId = SCOPE_IDENTITY();

        -- 3. Create Login User record
        INSERT INTO LoginUser (UserId, UserName, Password, Active, PasswordSalt)
        VALUES (@UserId, LOWER(@FirstName + CAST(@UserId AS varchar(10))), 'hashed_password_placeholder', 1, 'salt');

        -- 4. Create Student record
        INSERT INTO Student (UserId, StudentNo, AdmissionDate, FatherName, FatherPhoneNo, Active, CreateDate, SchoolId, ClassStdId)
        VALUES (@UserId, 'STU' + CAST(1000 + @UserId AS varchar(10)), GETDATE(), @FatherName, @FatherPhoneNo, 1, GETDATE(), @SchoolId, @ClassStdId);
        SET @NewStudentId = SCOPE_IDENTITY();

        -- 5. Find or Create YearClass
        DECLARE @YearClassId int;
        SELECT @YearClassId = Id FROM YearClass WHERE YearId = @AcademicYearId AND SchoolId = @SchoolId AND ClassId = @ClassStdId;
        
        IF @YearClassId IS NULL
        BEGIN
            INSERT INTO YearClass (YearId, SchoolId, ClassId) VALUES (@AcademicYearId, @SchoolId, @ClassStdId);
            SET @YearClassId = SCOPE_IDENTITY();
        END

        -- 6. Create YearClassStudent enrollment
        DECLARE @MaxRollNo int = 0;
        SELECT @MaxRollNo = ISNULL(MAX(RollNo), 0) FROM YearClassStudent WHERE YearClassId = @YearClassId;

        INSERT INTO YearClassStudent (YearClassId, StudentId, RollNo, CreatedDate, StatusId)
        VALUES (@YearClassId, @NewStudentId, @MaxRollNo + 1, GETDATE(), 1);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Stored Procedure: Mark Attendance
CREATE PROCEDURE dbo.sp_MarkAttendance
    @YearClassStudentId int,
    @Present bit,
    @EmployeeCode varchar(250)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Attendance (YearClassStudentId, AttendanceDate, Present, EmployeeCode, CreatedBy, CreatedDate)
    VALUES (@YearClassStudentId, GETDATE(), @Present, @EmployeeCode, 1, GETDATE());
END;
GO

-- Trigger: Deactivate corresponding User and LoginUser when Student is deactivated
CREATE TRIGGER dbo.tr_Student_Deactivate
ON Student
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(Active)
    BEGIN
        UPDATE u
        SET u.Active = i.Active
        FROM [User] u
        INNER JOIN inserted i ON u.Id = i.UserId;

        UPDATE lu
        SET lu.Active = i.Active
        FROM LoginUser lu
        INNER JOIN inserted i ON lu.UserId = i.UserId;
    END
END;
GO

-- Trigger: Audit Student Payments to EditHistory
CREATE TRIGGER dbo.tr_StudentPayment_Audit
ON StudentPayment
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO EditHistory (EditId, AppModuleId, Reason, EditedBy, EditedDate)
    SELECT 
        i.Id,
        15, -- App Module ID for "Student Payment"
        'Recorded payment of ' + CAST(i.Amount AS varchar(30)) + ' with concession ' + CAST(i.Concession AS varchar(30)),
        1, -- System user
        GETDATE()
    FROM inserted i;
END;
GO


-- ==========================================
-- 3. Populate Seed Data
-- ==========================================

-- Academic Year
INSERT INTO AcademicYear (YearName, Description, StartDate, EndDate, Active, SortOrder, CreatedDate)
VALUES ('2025-26', 'Academic Year 2025-2026', '2025-06-01', '2026-04-30', 1, 1, GETDATE());

DECLARE @AcadYearId int = SCOPE_IDENTITY();

-- School
INSERT INTO School (SchoolCode, SchoolName, SchoolNameOtherLang, Description, ActiveAcademicYearId, Medium)
VALUES ('COL001', 'Greenwood Science & Commerce College', N'ಗ್ರೀನ್‌ವುಡ್ ಕಾಲೇಜು', 'Premium Higher Secondary Institution', @AcadYearId, 'English');

DECLARE @SchoolId int = SCOPE_IDENTITY();

-- Classes
INSERT INTO ClassStd (ClassNumber, ClassName, Location, SortOrder) VALUES
(11, '1st PUC - Science', 'Science Block F1', 1),
(11, '1st PUC - Commerce', 'Commerce Block F2', 2),
(12, '2nd PUC - Science', 'Science Block S1', 3),
(12, '2nd PUC - Commerce', 'Commerce Block S2', 4);

-- Roles
INSERT INTO Role (RoleName, RoleCode, Description) VALUES
('Administrator', 'ADMIN', 'Full control'),
('Teacher', 'TEACHER', 'Class and subject activities'),
('Student', 'STUDENT', 'Access portals');

-- Fee Master & Year Class Fees
INSERT INTO FeeMaster (FeeName, FeeDescription, Active, FeeCode, FeeSubCode) VALUES
('Tuition Fee', 'Main academic fee', 1, 'TUI', 'ACC'),
('Library Fee', 'Library maintenance fee', 1, 'LIB', 'ACC'),
('Exam Fee', 'Term examinations fee', 1, 'EXM', 'ACC');

-- Bind Tuition Fee to YearClasses
-- Let's create YearClasses first and bind fees
DECLARE @Class1Id int, @Class2Id int;
SELECT @Class1Id = Id FROM ClassStd WHERE ClassName = '1st PUC - Science';
SELECT @Class2Id = Id FROM ClassStd WHERE ClassName = '2nd PUC - Science';

INSERT INTO YearClass (YearId, SchoolId, ClassId) VALUES 
(@AcadYearId, @SchoolId, @Class1Id),
(@AcadYearId, @SchoolId, @Class2Id);

DECLARE @Yc1Id int = (SELECT Id FROM YearClass WHERE ClassId = @Class1Id);
DECLARE @Yc2Id int = (SELECT Id FROM YearClass WHERE ClassId = @Class2Id);

-- Map fees
INSERT INTO YearClassFee (YearClassId, FeeId, ChargedAmount, CreatedDate, AllowConcession) VALUES
(@Yc1Id, (SELECT Id FROM FeeMaster WHERE FeeName = 'Tuition Fee'), 45000.00, GETDATE(), 1),
(@Yc1Id, (SELECT Id FROM FeeMaster WHERE FeeName = 'Library Fee'), 5000.00, GETDATE(), 0),
(@Yc2Id, (SELECT Id FROM FeeMaster WHERE FeeName = 'Tuition Fee'), 48000.00, GETDATE(), 1);

-- Subjects
INSERT INTO Subject (SubjectName, Description, Active, SubjectCode, SortOrder) VALUES
('Physics', 'PUC Physics', 1, 'PHY11', 1),
('Chemistry', 'PUC Chemistry', 1, 'CHE11', 2),
('Mathematics', 'PUC Mathematics', 1, 'MAT11', 3),
('Biology', 'PUC Biology', 1, 'BIO11', 4);

-- Register initial students using our Stored Procedure
DECLARE @NewStuId1 int, @NewStuId2 int, @NewStuId3 int;

EXEC dbo.sp_RegisterStudent 'Aarav', 'Sharma', '2008-05-15', 1, '9876543210', 'aarav.sharma@example.com', 'Rajesh Sharma', '9876543211', @Class1Id, @AcadYearId, @SchoolId, @NewStuId1 OUTPUT;
EXEC dbo.sp_RegisterStudent 'Ananya', 'Patel', '2008-09-22', 2, '9876543220', 'ananya.patel@example.com', 'Suresh Patel', '9876543221', @Class1Id, @AcadYearId, @SchoolId, @NewStuId2 OUTPUT;
EXEC dbo.sp_RegisterStudent 'Rohan', 'Das', '2007-12-10', 1, '9876543230', 'rohan.das@example.com', 'Amit Das', '9876543231', @Class2Id, @AcadYearId, @SchoolId, @NewStuId3 OUTPUT;

-- Add some payments for seed data
DECLARE @Ycs1Id int = (SELECT Id FROM YearClassStudent WHERE StudentId = @NewStuId1);
DECLARE @Ycs2Id int = (SELECT Id FROM YearClassStudent WHERE StudentId = @NewStuId2);
DECLARE @Ycf1Id int = (SELECT Id FROM YearClassFee WHERE YearClassId = @Yc1Id AND FeeId = (SELECT Id FROM FeeMaster WHERE FeeName = 'Tuition Fee'));

-- Student 1 pays 25000 tuition fee
INSERT INTO StudentPayment (YearClassStudentId, YearClassFeeId, Amount, TransactionId, Description, Concession)
VALUES (@Ycs1Id, @Ycf1Id, 25000.00, NULL, 'Partial Tuition Fee Payment', 0.00);

DECLARE @Payment1Id int = SCOPE_IDENTITY();

INSERT INTO StudentPaymentReceipt (StudentPaymentId, ReceiptMasterId, ReceiptNumber, YearClassStudentId, CreatedBy, CreatedDate)
VALUES (@Payment1Id, 1, 10001, @Ycs1Id, 1, GETDATE());

-- Student 2 pays full tuition fee (45000) with a 2000 concession
INSERT INTO StudentFeeConcession (YearClassStudentId, YearClassFeeId, Cencession, CreatedBy, CreatedDate)
VALUES (@Ycs2Id, @Ycf1Id, 2000.00, 1, GETDATE());

INSERT INTO StudentPayment (YearClassStudentId, YearClassFeeId, Amount, TransactionId, Description, Concession)
VALUES (@Ycs2Id, @Ycf1Id, 43000.00, NULL, 'Full Tuition Fee Payment', 2000.00);

DECLARE @Payment2Id int = SCOPE_IDENTITY();

INSERT INTO StudentPaymentReceipt (StudentPaymentId, ReceiptMasterId, ReceiptNumber, YearClassStudentId, CreatedBy, CreatedDate)
VALUES (@Payment2Id, 1, 10002, @Ycs2Id, 1, GETDATE());

-- Record some attendance
DECLARE @Ycs3Id int = (SELECT Id FROM YearClassStudent WHERE StudentId = @NewStuId3);

EXEC dbo.sp_MarkAttendance @Ycs1Id, 1, 'EMP011';
EXEC dbo.sp_MarkAttendance @Ycs2Id, 1, 'EMP011';
EXEC dbo.sp_MarkAttendance @Ycs3Id, 0, 'EMP012';

PRINT 'CollegeDb setup completed successfully!';
