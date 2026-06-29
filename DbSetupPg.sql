-- =====================================================================
-- PostgreSQL Database Setup Script for collegedb
-- =====================================================================

-- Drop existing views if they exist to avoid errors
DROP VIEW IF EXISTS "vFeeReceiptDetails" CASCADE;
DROP VIEW IF EXISTS "vStudentDashboardDetails" CASCADE;

-- Drop existing functions and procedures
DROP FUNCTION IF EXISTS "fn_GetStudentTotalPaidFee"(integer) CASCADE;
DROP FUNCTION IF EXISTS "fn_GetStudentFeeBalance"(integer) CASCADE;
DROP PROCEDURE IF EXISTS "sp_RegisterStudent"(varchar, varchar, date, integer, varchar, varchar, varchar, varchar, integer, integer, integer, integer) CASCADE;
DROP PROCEDURE IF EXISTS "sp_RegisterStudent"(varchar, varchar, timestamp, integer, varchar, varchar, varchar, varchar, integer, integer, integer, integer) CASCADE;
DROP PROCEDURE IF EXISTS "sp_RegisterStudent"(text, text, timestamp with time zone, integer, text, text, text, text, integer, integer, integer, integer) CASCADE;
DROP PROCEDURE IF EXISTS "sp_MarkAttendance"(integer, boolean, varchar) CASCADE;
DROP PROCEDURE IF EXISTS "sp_MarkAttendance"(integer, boolean, text) CASCADE;

-- Drop tables if they exist
DROP TABLE IF EXISTS "YearClassSubjectTeacher" CASCADE;
DROP TABLE IF EXISTS "YearClassSubject" CASCADE;
DROP TABLE IF EXISTS "YearClassStudentOtherFee" CASCADE;
DROP TABLE IF EXISTS "YearClassStudentNonRegularFee" CASCADE;
DROP TABLE IF EXISTS "YearClassStudentItem" CASCADE;
DROP TABLE IF EXISTS "YearClassStudent" CASCADE;
DROP TABLE IF EXISTS "YearClassItem" CASCADE;
DROP TABLE IF EXISTS "YearClassFee" CASCADE;
DROP TABLE IF EXISTS "YearClassExamSubjectStudent" CASCADE;
DROP TABLE IF EXISTS "YearClassExamSubject" CASCADE;
DROP TABLE IF EXISTS "YearClassExam" CASCADE;
DROP TABLE IF EXISTS "YearClass" CASCADE;
DROP TABLE IF EXISTS "WeekDay" CASCADE;
DROP TABLE IF EXISTS "Vendor" CASCADE;
DROP TABLE IF EXISTS "UserRole" CASCADE;
DROP TABLE IF EXISTS "UserEnquiry" CASCADE;
DROP TABLE IF EXISTS "User" CASCADE;
DROP TABLE IF EXISTS "TransactionTable" CASCADE;
DROP TABLE IF EXISTS "TimeTable" CASCADE;
DROP TABLE IF EXISTS "Teacher" CASCADE;
DROP TABLE IF EXISTS "sysdiagrams" CASCADE;
DROP TABLE IF EXISTS "Subject" CASCADE;
DROP TABLE IF EXISTS "StudentPaymentReceipt" CASCADE;
DROP TABLE IF EXISTS "StudentPayment" CASCADE;
DROP TABLE IF EXISTS "StudentFeeConcession" CASCADE;
DROP TABLE IF EXISTS "StudentEnquiry" CASCADE;
DROP TABLE IF EXISTS "Student" CASCADE;
DROP TABLE IF EXISTS "Stop" CASCADE;
DROP TABLE IF EXISTS "Stage" CASCADE;
DROP TABLE IF EXISTS "StaffSalaryItemPaid" CASCADE;
DROP TABLE IF EXISTS "StaffSalaryItem" CASCADE;
DROP TABLE IF EXISTS "StaffPayment" CASCADE;
DROP TABLE IF EXISTS "StaffAttendance" CASCADE;
DROP TABLE IF EXISTS "Staff" CASCADE;
DROP TABLE IF EXISTS "School" CASCADE;
DROP TABLE IF EXISTS "SaleItem" CASCADE;
DROP TABLE IF EXISTS "Sale" CASCADE;
DROP TABLE IF EXISTS "SalaryItem" CASCADE;
DROP TABLE IF EXISTS "Salary" CASCADE;
DROP TABLE IF EXISTS "RouteStop" CASCADE;
DROP TABLE IF EXISTS "Route" CASCADE;
DROP TABLE IF EXISTS "Room" CASCADE;
DROP TABLE IF EXISTS "RolePermission" CASCADE;
DROP TABLE IF EXISTS "Role" CASCADE;
DROP TABLE IF EXISTS "ReceiptMaster" CASCADE;
DROP TABLE IF EXISTS "Question" CASCADE;
DROP TABLE IF EXISTS "PurchaseItem" CASCADE;
DROP TABLE IF EXISTS "Purchase" CASCADE;
DROP TABLE IF EXISTS "ProfitLoss" CASCADE;
DROP TABLE IF EXISTS "PeriodTime" CASCADE;
DROP TABLE IF EXISTS "OrgInfo" CASCADE;
DROP TABLE IF EXISTS "OrgEvent" CASCADE;
DROP TABLE IF EXISTS "OrgAccount" CASCADE;
DROP TABLE IF EXISTS "OnlinePayment" CASCADE;
DROP TABLE IF EXISTS "MvcController" CASCADE;
DROP TABLE IF EXISTS "MvcAction" CASCADE;
DROP TABLE IF EXISTS "MessageTemplate" CASCADE;
DROP TABLE IF EXISTS "Message" CASCADE;
DROP TABLE IF EXISTS "LoginUserSchool" CASCADE;
DROP TABLE IF EXISTS "LoginUser" CASCADE;
DROP TABLE IF EXISTS "Library" CASCADE;
DROP TABLE IF EXISTS "ItemPrice" CASCADE;
DROP TABLE IF EXISTS "Item" CASCADE;
DROP TABLE IF EXISTS "IdCardConfigVal" CASCADE;
DROP TABLE IF EXISTS "House" CASCADE;
DROP TABLE IF EXISTS "Floor" CASCADE;
DROP TABLE IF EXISTS "FinancialYearBalance" CASCADE;
DROP TABLE IF EXISTS "FinancialYear" CASCADE;
DROP TABLE IF EXISTS "FinanceAccount" CASCADE;
DROP TABLE IF EXISTS "FeeMaster" CASCADE;
DROP TABLE IF EXISTS "ExamGrade" CASCADE;
DROP TABLE IF EXISTS "Exam" CASCADE;
DROP TABLE IF EXISTS "ElectiveSubject" CASCADE;
DROP TABLE IF EXISTS "ElectiveGroup" CASCADE;
DROP TABLE IF EXISTS "Elective" CASCADE;
DROP TABLE IF EXISTS "EditHistory" CASCADE;
DROP TABLE IF EXISTS "Document" CASCADE;
DROP TABLE IF EXISTS "DailyDiary" CASCADE;
DROP TABLE IF EXISTS "ClassStd" CASCADE;
DROP TABLE IF EXISTS "Chapter" CASCADE;
DROP TABLE IF EXISTS "Bus" CASCADE;
DROP TABLE IF EXISTS "BuildingFloor" CASCADE;
DROP TABLE IF EXISTS "Building" CASCADE;
DROP TABLE IF EXISTS "BookReturn" CASCADE;
DROP TABLE IF EXISTS "BookIssue" CASCADE;
DROP TABLE IF EXISTS "Book" CASCADE;
DROP TABLE IF EXISTS "BankTransaction" CASCADE;
DROP TABLE IF EXISTS "Bank" CASCADE;
DROP TABLE IF EXISTS "BalanceSheet" CASCADE;
DROP TABLE IF EXISTS "Attendance" CASCADE;
DROP TABLE IF EXISTS "AssignmentSubmission" CASCADE;
DROP TABLE IF EXISTS "Assignment" CASCADE;
DROP TABLE IF EXISTS "AppEnum" CASCADE;
DROP TABLE IF EXISTS "AppDefault" CASCADE;
DROP TABLE IF EXISTS "AppConfigVal" CASCADE;
DROP TABLE IF EXISTS "AddressEnquiry" CASCADE;
DROP TABLE IF EXISTS "Address" CASCADE;
DROP TABLE IF EXISTS "AccountHead" CASCADE;
DROP TABLE IF EXISTS "AcademicYear" CASCADE;

-- =====================================================================
-- Create Tables
-- =====================================================================

CREATE TABLE "AcademicYear" (
    "Id" SERIAL PRIMARY KEY,
    "YearName" varchar(50),
    "Description" varchar(250),
    "StartDate" date,
    "EndDate" date,
    "Active" boolean,
    "SortOrder" integer,
    "PreviousYearId" integer,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "AccountHead" (
    "Id" SERIAL PRIMARY KEY,
    "AccountName" varchar(50),
    "ShortDescription" varchar(250),
    "LongDescription" varchar(250),
    "ParentAccId" integer,
    "AccGrpCode" char(2),
    "AccSubGrpCode" char(3),
    "AccTranTypeId" integer,
    "DisplayOrder" integer,
    "ProfitLossId" integer,
    "BalanceSheetId" integer,
    "LongDescriptionNoUniCode" varchar(250)
);

CREATE TABLE "Address" (
    "Id" SERIAL PRIMARY KEY,
    "HouseNo" varchar(50),
    "StreetName" varchar(1000),
    "LocationOrVillage" varchar(100),
    "Hobli" varchar(50),
    "SubDistOrTq" varchar(50),
    "District" varchar(50),
    "State" varchar(50),
    "PinCode" varchar(6),
    "CreatedBy" varchar(50),
    "CreatedDate" timestamp
);

CREATE TABLE "AddressEnquiry" (
    "Id" SERIAL PRIMARY KEY,
    "HouseNo" varchar(50),
    "StreetName" varchar(8000),
    "LocationOrVillage" varchar(8000),
    "Hobli" varchar(50),
    "SubDistOrTq" varchar(50),
    "District" varchar(50),
    "State" varchar(50),
    "PinCode" varchar(6),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "AppConfigVal" (
    "Id" SERIAL PRIMARY KEY,
    "ConfigKey" varchar(50),
    "Description" varchar(1000),
    "ValString" varchar(1000),
    "ValInt" integer,
    "ValDecimal" numeric(8,2),
    "ValMoney" numeric(19,4),
    "ValDate" timestamp,
    "ValBool" boolean
);

CREATE TABLE "AppDefault" (
    "Id" SERIAL PRIMARY KEY,
    "TableName" varchar(50),
    "ColumnName" varchar(50),
    "DefaultValue" varchar(250)
);

CREATE TABLE "AppEnum" (
    "Id" SERIAL PRIMARY KEY,
    "GroupName" varchar(50),
    "DisplayValue" varchar(50),
    "Description" varchar(250),
    "SortOrder" integer,
    "Active" boolean,
    "ValueCode" varchar(20)
);

CREATE TABLE "Assignment" (
    "Id" SERIAL PRIMARY KEY,
    "TeacherId" integer,
    "YearClassSubjectId" integer,
    "Title" varchar(100),
    "Description" char(1000),
    "FilePath" varchar(250),
    "MaxMarks" integer,
    "Active" boolean,
    "CreatedBy" integer,
    "CreatedDate" timestamp,
    "AssignmentDate" timestamp
);

CREATE TABLE "AssignmentSubmission" (
    "Id" SERIAL PRIMARY KEY,
    "StudentId" integer,
    "AssignmentId" integer,
    "FilePath" varchar(250),
    "Status" integer,
    "Marks" integer,
    "Grade" integer,
    "Remarks" varchar(500),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "Attendance" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassStudentId" integer,
    "AttendanceDate" timestamp,
    "Present" boolean,
    "EmployeeCode" varchar(250),
    "SerialNumber" varchar(250),
    "Description" varchar(250),
    "CreatedBy" integer,
    "CreatedDate" timestamp,
    "MessegeSend" boolean
);

CREATE TABLE "BalanceSheet" (
    "Id" SERIAL PRIMARY KEY,
    "GroupName" varchar(250),
    "GroupNameOtherLang" varchar(250),
    "BsGrpCode" varchar(3),
    "Liability" boolean,
    "Asset" boolean,
    "SortOrder" integer,
    "GroupNameOtherLangNoUniCode" varchar(250)
);

CREATE TABLE "Bank" (
    "Id" SERIAL PRIMARY KEY,
    "BankName" varchar(50),
    "AccountNo" varchar(25),
    "IfscCode" varchar(25),
    "Branch" varchar(50),
    "BankAddress" varchar(250)
);

CREATE TABLE "BankTransaction" (
    "Id" SERIAL PRIMARY KEY,
    "OrgAccountId" integer,
    "TransactionDate" timestamp,
    "Amount" numeric(19,4),
    "TransactionTypeId" integer,
    "PaymentMethodId" integer,
    "ReferenceNumber" varchar(50),
    "Description" varchar(250),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "Book" (
    "Id" SERIAL PRIMARY KEY,
    "LibraryId" integer,
    "BookName" varchar(1000),
    "BookNumber" integer,
    "Author" varchar(250),
    "Price" numeric(19,4),
    "PublishDate" date,
    "Quantity" numeric(6,2),
    "Description" varchar(1000),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "BookIssue" (
    "Id" SERIAL PRIMARY KEY,
    "LibraryId" integer,
    "BookId" integer,
    "YearClassStudentId" integer,
    "StaffId" integer,
    "LibraryCardNumber" varchar(50),
    "IssueDate" date,
    "DueDate" date,
    "Description" varchar(1000),
    "CreatedBy" integer,
    "CreatedDate" timestamp,
    "Status" boolean
);

CREATE TABLE "BookReturn" (
    "Id" SERIAL PRIMARY KEY,
    "BookIssueId" integer,
    "AppEnumId" integer,
    "ReturnDate" date,
    "PenaltyAmount" numeric(19,4),
    "TransactionId" integer,
    "Description" varchar(1000),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "Building" (
    "Id" SERIAL PRIMARY KEY,
    "BuildingName" varchar(250),
    "Description" varchar(1000)
);

CREATE TABLE "BuildingFloor" (
    "Id" SERIAL PRIMARY KEY,
    "BuildingId" integer,
    "FloorId" integer
);

CREATE TABLE "Bus" (
    "Id" SERIAL PRIMARY KEY,
    "BusRegNo" varchar(150),
    "Make" varchar(50),
    "Model" varchar(10),
    "PurchaseDate" date,
    "PurchaseAmount" numeric(19,4),
    "GpsTracking" boolean,
    "CcCamera" boolean,
    "AirConditioner" boolean,
    "TrackingUrl" varchar(250)
);

CREATE TABLE "Chapter" (
    "Id" SERIAL PRIMARY KEY,
    "SubjectId" integer,
    "ChapterNo" varchar(15),
    "ChapterTitle" varchar(50),
    "Description" varchar(250),
    "Active" boolean,
    "CreatedBy" integer,
    "CreatedDate" date
);

CREATE TABLE "ClassStd" (
    "Id" SERIAL PRIMARY KEY,
    "ClassNumber" integer,
    "ClassName" varchar(50),
    "Location" varchar(50),
    "StsNumber" varchar(10),
    "ColorCode" varchar(250),
    "LastView" timestamp,
    "SortOrder" integer
);

CREATE TABLE "DailyDiary" (
    "Id" SERIAL PRIMARY KEY,
    "StaffId" integer,
    "DairyDate" timestamp,
    "Description" char(1000),
    "YearClassSubjectId" integer
);

CREATE TABLE "Document" (
    "Id" SERIAL PRIMARY KEY,
    "DocumentName" varchar(50),
    "Description" varchar(250),
    "FilePath" varchar(250),
    "Active" boolean
);

CREATE TABLE "EditHistory" (
    "Id" SERIAL PRIMARY KEY,
    "EditId" integer,
    "AppModuleId" integer,
    "Reason" varchar(4000),
    "EditedBy" integer,
    "EditedDate" timestamp
);

CREATE TABLE "Elective" (
    "Id" SERIAL PRIMARY KEY,
    "ElectiveGroupId" integer,
    "ElectiveName" varchar(1000),
    "Description" varchar(1000),
    "SortOrder" integer,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "ElectiveGroup" (
    "Id" SERIAL PRIMARY KEY,
    "ElectiveGroupName" char(250),
    "Description" char(250),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "ElectiveSubject" (
    "Id" SERIAL PRIMARY KEY,
    "ElectiveId" integer,
    "SubjectId" integer
);

CREATE TABLE "Exam" (
    "Id" SERIAL PRIMARY KEY,
    "ExamName" varchar(50),
    "Description" varchar(250)
);

CREATE TABLE "ExamGrade" (
    "Id" SERIAL PRIMARY KEY,
    "GradName" varchar(50),
    "GradLevel" integer,
    "WeightFrom" numeric(6,2),
    "WeightTo" numeric(6,2),
    "Active" boolean,
    "FinalResult" varchar(250)
);

CREATE TABLE "FeeMaster" (
    "Id" SERIAL PRIMARY KEY,
    "FeeName" varchar(50),
    "FeeDescription" varchar(250),
    "ReceiptId" integer,
    "SortOrder" integer,
    "FeeCode" char(3),
    "FeeSubCode" char(3),
    "Active" boolean
);

CREATE TABLE "FinanceAccount" (
    "Id" SERIAL PRIMARY KEY,
    "AccountHead" varchar(50),
    "Description" varchar(250),
    "Active" boolean,
    "ParentAccountId" integer,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "FinancialYear" (
    "Id" SERIAL PRIMARY KEY,
    "YearName" varchar(50),
    "Description" varchar(250),
    "StartDate" date,
    "EndDate" date,
    "PerviousYearId" integer,
    "Finalized" boolean,
    "DisplayOrder" integer,
    "Display" boolean,
    "Active" boolean,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "FinancialYearBalance" (
    "Id" SERIAL PRIMARY KEY,
    "FinancialYearId" integer,
    "AccountHeadId" integer,
    "ReceiptOpenBal" numeric(19,4),
    "ReceiptCloseBal" numeric(19,4),
    "PaymentOpenBal" numeric(19,4),
    "PaymentCloseBal" numeric(19,4),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "Floor" (
    "Id" SERIAL PRIMARY KEY,
    "FloorName" varchar(250),
    "Description" varchar(1000)
);

CREATE TABLE "House" (
    "Id" SERIAL PRIMARY KEY,
    "HouseNumber" integer,
    "HouseName" varchar(100),
    "HouseDescription" varchar(100)
);

CREATE TABLE "IdCardConfigVal" (
    "Id" SERIAL PRIMARY KEY,
    "TrustName" varchar(250),
    "HeadBackgroundColor" varchar(250),
    "Logo" boolean,
    "TopBanner" boolean,
    "CurrentYear" boolean,
    "IdTitle" varchar(150),
    "CandidatePhotoLeftSide" boolean,
    "CandidatePhotoRightSide" boolean,
    "CandidateNameColor" varchar(50),
    "SignName" varchar(250),
    "BottomBackground1" varchar(150),
    "BottomBackground2" varchar(150),
    "Website" varchar(3000),
    "CandidateAadharNo" boolean,
    "CandidateMobileNo" boolean,
    "FatherName" boolean,
    "MotherName" boolean,
    "DateOfBirth" boolean,
    "PlaceOfBirth" boolean,
    "RollNo" boolean,
    "CandidateEmail" boolean,
    "BloodGroup" boolean,
    "QrCode" boolean,
    "ShowTaluka" boolean,
    "ShowDist" boolean,
    "STSNumber" boolean,
    "CandidateGender" boolean
);

CREATE TABLE "Item" (
    "Id" SERIAL PRIMARY KEY,
    "ItemName" varchar(100),
    "Description" varchar(250),
    "Price" numeric(19,4),
    "MinPrice" numeric(19,4),
    "MaxPrice" numeric(19,4),
    "UnitId" integer,
    "GstSlabId" integer,
    "SaleItem" boolean,
    "PurchaseItem" boolean,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "ItemPrice" (
    "Id" SERIAL PRIMARY KEY,
    "ItemId" integer,
    "Price" numeric(19,4),
    "MinPrice" numeric(19,4),
    "MaxPrice" numeric(19,4),
    "StartDate" date,
    "EndDate" date,
    "Active" boolean
);

CREATE TABLE "Library" (
    "Id" SERIAL PRIMARY KEY,
    "LibraryName" varchar(1000),
    "LibraryNumber" varchar(250),
    "Location" varchar(1000),
    "Status" boolean,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "LoginUser" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" integer,
    "UserName" varchar(50),
    "Password" varchar(1000),
    "Active" boolean,
    "PasswordSalt" varchar(1000)
);

CREATE TABLE "LoginUserSchool" (
    "Id" SERIAL PRIMARY KEY,
    "LoginUserId" integer,
    "SchoolId" integer,
    "Active" boolean,
    "CreatedDate" timestamp,
    "CreatedBy" integer,
    "IsDefault" boolean
);

CREATE TABLE "Message" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" integer,
    "UserMessage" varchar(1000),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "MessageTemplate" (
    "Id" SERIAL PRIMARY KEY,
    "TemplateName" varchar(250),
    "TemplateFormat" varchar(1000),
    "Var1Length" integer,
    "Var2Length" integer,
    "Var3Length" integer
);

CREATE TABLE "MvcAction" (
    "Id" SERIAL PRIMARY KEY,
    "ActionName" varchar(50)
);

CREATE TABLE "MvcController" (
    "Id" SERIAL PRIMARY KEY,
    "ControllerName" varchar(50)
);

CREATE TABLE "OnlinePayment" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassStudentId" integer,
    "OrderId" varchar(100),
    "OrderDate" timestamp,
    "Amount" numeric(8,2),
    "PaymentId" varchar(100),
    "PaymentDate" timestamp,
    "PaymentMethod" varchar(250),
    "ReferenceNumber" varchar(250),
    "Email" varchar(100),
    "PhoneNumber" varchar(15),
    "Paid" boolean,
    "CreatedBy" varchar(20),
    "CreatedDate" timestamp,
    "Applied" boolean
);

CREATE TABLE "OrgAccount" (
    "Id" SERIAL PRIMARY KEY,
    "BankId" integer,
    "AccountHeadId" integer,
    "StartDate" date,
    "EndDate" date,
    "Balance" numeric(19,4),
    "Active" boolean
);

CREATE TABLE "OrgEvent" (
    "Id" SERIAL PRIMARY KEY,
    "EventName" varchar(250),
    "Description" varchar(1000),
    "StartDate" timestamp,
    "EndDate" timestamp,
    "ShowOnDashboard" boolean,
    "Active" boolean,
    "CreatedBy" integer,
    "CreatedDate" timestamp,
    "EventTypeId" integer,
    "Paid" boolean
);

CREATE TABLE "OrgInfo" (
    "Id" SERIAL PRIMARY KEY,
    "OrgName" varchar(250),
    "OrgShortName" varchar(50),
    "StartDate" date,
    "AddressId" integer,
    "Phone1" varchar(15),
    "Phone2" varchar(15),
    "Email" varchar(50),
    "Website" varchar(50),
    "LogoPath" varchar(1000),
    "BannerPath" varchar(1000),
    "AppOrgInfoId" integer,
    "AppSchoolId" integer
);

CREATE TABLE "PeriodTime" (
    "Id" SERIAL PRIMARY KEY,
    "PeriodName" varchar(250),
    "Description" varchar(1000),
    "PeriodStartTime" time,
    "PeriodEndTime" time,
    "SortOrder" integer
);

CREATE TABLE "ProfitLoss" (
    "Id" SERIAL PRIMARY KEY,
    "GroupName" varchar(250),
    "GroupNameOtherLang" varchar(250),
    "Expenditure" boolean,
    "Income" boolean,
    "SortOrder" integer,
    "GroupNameOtherLanguNoUniCode" varchar(250)
);

CREATE TABLE "Purchase" (
    "Id" SERIAL PRIMARY KEY,
    "VendorId" integer,
    "PurchaseDate" date,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "PurchaseItem" (
    "Id" SERIAL PRIMARY KEY,
    "PurchaseId" integer,
    "ItemId" integer,
    "Price" numeric(19,4),
    "Quantity" numeric(6,2),
    "UnitId" integer,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "Question" (
    "Id" SERIAL PRIMARY KEY,
    "ClassId" integer,
    "SubjectId" integer
);

CREATE TABLE "ReceiptMaster" (
    "Id" SERIAL PRIMARY KEY,
    "ReceiptName" varchar(50),
    "Description" varchar(1000),
    "ReceiptCode" integer,
    "ReceiptDisplay" varchar(50),
    "NumberOfCopy" integer,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "Role" (
    "Id" SERIAL PRIMARY KEY,
    "RoleName" varchar(50),
    "RoleCode" varchar(10),
    "Description" varchar(250)
);

CREATE TABLE "RolePermission" (
    "Id" SERIAL PRIMARY KEY,
    "RoleId" integer,
    "ControllerId" integer,
    "ActionId" integer,
    "Active" boolean
);

CREATE TABLE "Room" (
    "Id" SERIAL PRIMARY KEY,
    "BuildingFloorId" integer,
    "RoomNameOrNum" varchar(250),
    "Description" varchar(1000),
    "RoomSize" integer,
    "RoomType" integer,
    "AirCondition" boolean,
    "WiFi" boolean,
    "Television" boolean,
    "ChargeAmt" numeric(19,4)
);

CREATE TABLE "Route" (
    "Id" SERIAL PRIMARY KEY,
    "RouteNumber" varchar(50),
    "Description" varchar(250),
    "BusId" integer,
    "DriverId" integer,
    "CoordinatorId" integer
);

CREATE TABLE "RouteStop" (
    "Id" SERIAL PRIMARY KEY,
    "RouteId" integer,
    "StopId" integer,
    "PIckupTime" time,
    "DropTime" time,
    "Description" varchar(250)
);

CREATE TABLE "Salary" (
    "Id" SERIAL PRIMARY KEY,
    "TransactionId" integer,
    "Year" integer,
    "Month" integer,
    "Description" varchar(250),
    "CreatedBy" integer,
    "CreatedDate" timestamp,
    "StaffId" integer
);

CREATE TABLE "SalaryItem" (
    "Id" SERIAL PRIMARY KEY,
    "SalaryItemName" varchar(250),
    "Description" varchar(1000),
    "Earning" boolean,
    "Deduction" boolean,
    "PercentOf" integer,
    "Percentage" numeric(6,2),
    "Active" boolean,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "Sale" (
    "Id" SERIAL PRIMARY KEY,
    "CustomerId" integer,
    "InvoiceNo" integer,
    "SaleDate" timestamp,
    "SubTotal" numeric(19,4),
    "SgstTotal" numeric(19,4),
    "CgstTotal" numeric(19,4),
    "DiscountPercentage" numeric(4,2),
    "DiscountAmount" numeric(19,4),
    "TotalAmount" numeric(19,4),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "SaleItem" (
    "Id" SERIAL PRIMARY KEY,
    "SaleId" integer,
    "ItemId" integer,
    "Price" numeric(19,4),
    "Quantity" numeric(6,2),
    "UnitId" integer,
    "Amount" numeric(19,4),
    "GST" numeric(19,4),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "School" (
    "Id" SERIAL PRIMARY KEY,
    "SchoolCode" varchar(10),
    "SchoolName" varchar(1000),
    "SchoolNameOtherLang" varchar(1000),
    "Description" varchar(1000),
    "LogoPath" varchar(1000),
    "AddressId" integer,
    "BannerPath" varchar(1000),
    "MobileNo1" varchar(10),
    "MobileNo2" varchar(10),
    "HeadSign1" varchar(1000),
    "HeadSign2" varchar(1000),
    "AppOrgInfoId" integer,
    "AppSchoolId" integer,
    "ActiveAcademicYearId" integer,
    "DiseCode" varchar(250),
    "PayGatewayKeyId" varchar(250),
    "PayGatewaySecrateCode" varchar(50),
    "Medium" varchar(10)
);

CREATE TABLE "Staff" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" integer,
    "RoleId" integer,
    "StartDate" date,
    "EndDate" date,
    "Salary" numeric(19,4),
    "HistoryId" integer,
    "Active" boolean,
    "EmpNumber" varchar(10),
    "Qualification" varchar(50),
    "Photo" varchar(225),
    "ColorCode" varchar(250),
    "BankId" integer,
    "StaffTypeId" integer,
    "StaffGrade" integer
);

CREATE TABLE "StaffAttendance" (
    "Id" SERIAL PRIMARY KEY,
    "StaffId" integer,
    "AttendanceDate" timestamp,
    "Present" boolean,
    "Description" varchar(250),
    "EmployeeCode" varchar(250),
    "SerialNumber" varchar(250),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "StaffPayment" (
    "Id" SERIAL PRIMARY KEY,
    "AccountHeadId" integer,
    "YearId" integer,
    "StaffId" integer,
    "TransactionId" integer,
    "Description" varchar(1000),
    "StartDate" date,
    "EndDate" date,
    "CreatedBy" integer,
    "CreateDate" timestamp
);

CREATE TABLE "StaffSalaryItem" (
    "Id" SERIAL PRIMARY KEY,
    "StaffId" integer,
    "SalaryItemId" integer,
    "Amount" numeric(8,2),
    "Active" boolean,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "StaffSalaryItemPaid" (
    "Id" SERIAL PRIMARY KEY,
    "StaffPaymentId" integer,
    "SalaryItemId" integer,
    "Amount" numeric(19,4),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "Stage" (
    "Id" SERIAL PRIMARY KEY,
    "StageName" varchar(250),
    "Description" varchar(250),
    "ChargeAmt" numeric(19,4)
);

CREATE TABLE "Stop" (
    "Id" SERIAL PRIMARY KEY,
    "StageId" integer,
    "StopName" varchar(250),
    "Description" varchar(250),
    "SortOrder" integer
);

CREATE TABLE "Student" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" integer,
    "StudentNo" varchar(100),
    "StsOrRegNo" varchar(50),
    "RegNo" varchar(50),
    "AdmissionDate" date,
    "FatherName" varchar(50),
    "MotherName" varchar(50),
    "PlaceOfBirth" varchar(50),
    "AadharNo" varchar(12),
    "StudentPhoto" varchar(250),
    "FatherAadharNo" varchar(12),
    "MotherAadharNo" varchar(12),
    "FatherPhoneNo" varchar(10),
    "MotherPhoneNo" varchar(10),
    "FatherEmail" varchar(50),
    "MotherEmail" varchar(50),
    "FatherPhoto" varchar(250),
    "MotherPhoto" varchar(250),
    "MotherTongue" integer,
    "TeachingMedium" integer,
    "CasteCategory" integer,
    "FatherCaste" integer,
    "MotherCaste" integer,
    "StudentCasteCertNo" varchar(50),
    "FatherCasteCertNo" varchar(50),
    "MotherCasteCertNo" varchar(50),
    "BplCardHolder" boolean,
    "RationCardNumber" varchar(50),
    "BhagyaLaxmiBondNo" varchar(50),
    "SpecialNeed" integer,
    "ExploitGroup" integer,
    "PrevSchoolInfoExists" boolean,
    "PrevSchoolName" varchar(1000),
    "PrevSyllabus" integer,
    "TransferLetterNo" varchar(50),
    "TransferLetterDate" date,
    "PrevSchoolDiceCode" varchar(50),
    "PrevSchoolCategory" integer,
    "PrevSchoolAddress" varchar(250),
    "EarlyLateAdmissionReason" varchar(250),
    "AppEnums" integer,
    "Active" boolean,
    "CreateDate" timestamp,
    "CreatedBy" integer,
    "SchoolId" integer,
    "Caste" varchar(1000),
    "StatusId" integer,
    "AdmssionFor" integer,
    "Income" varchar(1000),
    "Relegion" integer,
    "ClassStdId" integer,
    "EnrollmentNo" varchar(500),
    "FatherOccupation" varchar(50),
    "MotherOccupation" varchar(50),
    "IncomeCertificate" varchar(100),
    "PenNumber" varchar(50),
    "LastView" timestamp,
    "AdmissionNo" varchar(15),
    "TCNumber" integer,
    "TCScheduledCaste" boolean,
    "TCQulToNextStd" boolean,
    "TCNoOfDaysLeaving" integer,
    "TCNoOfDaysAttend" integer,
    "TCReceivedDate" date,
    "TCIssueDate" date
);

CREATE TABLE "StudentEnquiry" (
    "Id" SERIAL PRIMARY KEY,
    "UserEnquiryId" integer,
    "EnquiryDate" date,
    "FatherName" varchar(50),
    "MotherName" varchar(50),
    "PlaceOfBirth" varchar(50),
    "AadharNo" varchar(12),
    "StudentPhoto" varchar(250),
    "FatherAadharNo" varchar(12),
    "MotherAadharNo" varchar(12),
    "FatherPhoneNo" varchar(10),
    "MotherPhoneNo" varchar(10),
    "FatherEmail" varchar(50),
    "MotherEmail" varchar(50),
    "FatherPhoto" varchar(250),
    "MotherPhoto" varchar(250),
    "MotherTongue" integer,
    "TeachingMedium" integer,
    "CasteCategory" integer,
    "FatherCaste" integer,
    "MotherCaste" integer,
    "SpecialNeed" integer,
    "ExploitGroup" integer,
    "PrevSchoolInfoExists" boolean,
    "PrevSchoolName" varchar(250),
    "PrevSyllabus" integer,
    "PrevSchoolDiceCode" varchar(50),
    "PrevSchoolCategory" integer,
    "PrevSchoolAddress" varchar(250),
    "EarlyLateAdmissionReason" varchar(250),
    "Active" boolean,
    "CreateDate" timestamp,
    "CreatedBy" integer,
    "SchoolId" integer,
    "Caste" varchar(1000),
    "StatusId" integer,
    "AdmssionFor" integer,
    "Income" varchar(1000),
    "Relegion" integer,
    "ClassStdId" integer,
    "StudentCasteCertNo" varchar(50),
    "FatherCasteCertNo" varchar(50),
    "MotherCasteCertNo" varchar(50),
    "BplCardHolder" boolean,
    "RationCardNumber" varchar(50)
);

CREATE TABLE "StudentFeeConcession" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassStudentId" integer,
    "YearClassFeeId" integer,
    "Cencession" numeric(19,4),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "StudentPayment" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassStudentId" integer,
    "YearClassFeeId" integer,
    "Amount" numeric(19,4),
    "TransactionId" integer,
    "Description" varchar(250),
    "Concession" numeric(19,4),
    "StudentPaymentReceiptId" integer
);

CREATE TABLE "StudentPaymentReceipt" (
    "Id" SERIAL PRIMARY KEY,
    "StudentPaymentId" integer,
    "ReceiptMasterId" integer,
    "ReceiptNumber" integer,
    "YearClassStudentId" integer,
    "TransactionId" integer,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "Subject" (
    "Id" SERIAL PRIMARY KEY,
    "SubjectName" varchar(50),
    "Description" varchar(250),
    "Active" boolean,
    "ColorCode" varchar(250),
    "SubjectCode" varchar(50),
    "MarksCardSectionId" integer,
    "SortOrder" integer
);

CREATE TABLE "sysdiagrams" (
    "name" varchar(128) NOT NULL,
    "principal_id" integer NOT NULL,
    "diagram_id" SERIAL PRIMARY KEY,
    "version" integer,
    "definition" bytea
);

CREATE TABLE "Teacher" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" integer,
    "StartDate" date,
    "EndDate" date,
    "CreatedDate" timestamp,
    "CreatedBy" integer,
    "TeacherPhoto" varchar(225),
    "ColorCode" varchar(250),
    "StaffId" integer
);

CREATE TABLE "TimeTable" (
    "Id" SERIAL PRIMARY KEY,
    "PeriodTimeId" integer,
    "YearClassSubjectTeacherId" integer,
    "Description" varchar(1000),
    "CreatedBy" integer,
    "CreatedDate" timestamp,
    "WeekDayId" integer
);

CREATE TABLE "TransactionTable" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassStudentId" integer,
    "StaffId" integer,
    "AccountHeadId" integer,
    "TransactionDate" date,
    "VoucherNo" varchar(50),
    "Amount" numeric(19,4),
    "TransactionTypeId" integer,
    "ModTransactionTypeId" integer,
    "PaymentMethodId" integer,
    "ReferenceNumber" varchar(50),
    "Description" varchar(250),
    "CreatedBy" integer,
    "CreatedDate" timestamp,
    "OrgAccountId" integer,
    "TranReferId" integer,
    "InvoiceNo" integer
);

CREATE TABLE "User" (
    "Id" SERIAL PRIMARY KEY,
    "FirstName" varchar(50),
    "MiddleName" varchar(50),
    "LastName" varchar(50),
    "DOB" date,
    "Gender" integer,
    "AddressId" integer,
    "MobileNo1" varchar(10),
    "MobileNo2" varchar(10),
    "Email" varchar(100),
    "Active" boolean,
    "HistoryId" integer,
    "CreatedBy" varchar(50),
    "CreatedDate" date,
    "FormattedAddress" varchar(250),
    "FormattedAddress1" varchar(250),
    "PermAddressId" integer,
    "TempAddressId" integer,
    "AadhaarNo" varchar(12),
    "PanNumber" varchar(10),
    "Email2" varchar(100),
    "BioMaxId" varchar(50),
    "BloodGroup" integer,
    "MobilePIN" integer,
    "BioMaxPush" integer
);

CREATE TABLE "UserEnquiry" (
    "Id" SERIAL PRIMARY KEY,
    "FirstName" varchar(50),
    "MiddleName" varchar(50),
    "LastName" varchar(50),
    "DOB" date,
    "Gender" integer,
    "AddressEnquiryId" integer,
    "MobileNo1" varchar(10),
    "MobileNo2" varchar(10),
    "Email" varchar(100),
    "CreatedBy" varchar(50),
    "CreatedDate" timestamp,
    "Active" boolean
);

CREATE TABLE "UserRole" (
    "Id" SERIAL PRIMARY KEY,
    "LoginUserId" integer,
    "RoleId" integer,
    "Active" boolean
);

CREATE TABLE "Vendor" (
    "Id" SERIAL PRIMARY KEY,
    "VendorName" varchar(1000),
    "ContactPerasonId" integer,
    "Favorite" boolean,
    "Active" boolean,
    "Createdby" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "WeekDay" (
    "Id" SERIAL PRIMARY KEY,
    "DayName" varchar(50),
    "Description" varchar(1000)
);

CREATE TABLE "YearClass" (
    "Id" SERIAL PRIMARY KEY,
    "YearId" integer,
    "SchoolId" integer,
    "ClassId" integer
);

CREATE TABLE "YearClassExam" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassId" integer,
    "ExamId" integer,
    "ExamStart" timestamp,
    "ExamEnd" timestamp,
    "Published" boolean,
    "ExamMessage" varchar(500),
    "Weightage" numeric(8,2)
);

CREATE TABLE "YearClassExamSubject" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassExamId" integer,
    "YearClassSubjectId" integer,
    "ExamStart" timestamp,
    "ExamEnd" timestamp,
    "Status" boolean,
    "InternalMarks" numeric(6,2),
    "NoteBookMaxMarks" numeric(6,2),
    "SeaMaxMarks" numeric(6,2),
    "ExamMarks" numeric(6,2),
    "PassingMarks" numeric(6,2),
    "Weightage" numeric(8,2),
    "PresentDays" numeric(6,2),
    "WorkingDays" numeric(6,2),
    "Discipline" varchar(10)
);

CREATE TABLE "YearClassExamSubjectStudent" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassStudentId" integer,
    "YearClassExamSubjectId" integer,
    "Grade" varchar(10),
    "Percentage" numeric(5,2),
    "CreatedBy" integer,
    "CreatedDate" timestamp,
    "NoteBook" numeric(6,2),
    "Sea" numeric(6,2),
    "InternalMarksAttained" numeric(6,2),
    "ExamMarksAttained" numeric(6,2),
    "PresentDays" numeric(6,2),
    "WorkingDays" numeric(6,2),
    "Discipline" varchar(10),
    "Remarks" varchar(1000),
    "IsAbsent" boolean
);

CREATE TABLE "YearClassFee" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassId" integer,
    "FeeId" integer,
    "ChargedAmount" numeric(19,4),
    "CreatedBy" integer,
    "CreatedDate" timestamp,
    "UpdatedBy" integer,
    "UpdatedDate" timestamp,
    "AllowConcession" boolean,
    "FeeType" integer
);

CREATE TABLE "YearClassItem" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassId" integer,
    "ItemId" integer,
    "Quantity" numeric(6,2),
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "YearClassStudent" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassId" integer,
    "StudentId" integer,
    "RollNo" integer,
    "HostelRoomId" integer,
    "StopId" integer,
    "StatusId" integer,
    "HouseId" integer,
    "CreatedBy" integer,
    "CreatedDate" timestamp,
    "Combination" integer,
    "StageId" integer,
    "DropStopId" integer,
    "ExamRollNumber" varchar(50)
);

CREATE TABLE "YearClassStudentItem" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassStudentId" integer,
    "YearClassItemId" integer,
    "Quantity" numeric(6,2),
    "Amount" numeric(19,4),
    "SaleDate" timestamp,
    "CreatedBy" integer,
    "CreatedDate" timestamp
);

CREATE TABLE "YearClassStudentNonRegularFee" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassStudentId" integer,
    "YearClassFeeId" integer
);

CREATE TABLE "YearClassStudentOtherFee" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassStudentId" integer,
    "YearClassFeeId" integer,
    "Amount" numeric(19,4),
    "Description" varchar(500)
);

CREATE TABLE "YearClassSubject" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassId" integer,
    "SubjectId" integer
);

CREATE TABLE "YearClassSubjectTeacher" (
    "Id" SERIAL PRIMARY KEY,
    "YearClassSubjectId" integer,
    "TeacherId" integer,
    "IsClassTeacher" boolean,
    "Active" boolean,
    "StartDate" date,
    "EndDate" date
);

-- =====================================================================
-- Create Functions, Procedures, Views, and Triggers
-- =====================================================================

-- Function: Get total student payments
CREATE OR REPLACE FUNCTION "fn_GetStudentTotalPaidFee"(
    "p_YearClassStudentId" integer
)
RETURNS numeric
AS $$
DECLARE
    v_TotalPaid numeric = 0;
BEGIN
    SELECT COALESCE(SUM("Amount"), 0)
    INTO v_TotalPaid
    FROM "StudentPayment"
    WHERE "YearClassStudentId" = "p_YearClassStudentId";
    
    RETURN v_TotalPaid;
END;
$$ LANGUAGE plpgsql;

-- Function: Get student fee balance
CREATE OR REPLACE FUNCTION "fn_GetStudentFeeBalance"(
    "p_YearClassStudentId" integer
)
RETURNS numeric
AS $$
DECLARE
    v_TotalCharged numeric = 0;
    v_TotalConcession numeric = 0;
    v_TotalPaid numeric = 0;
    v_YearClassId integer = 0;
BEGIN
    -- Get student class enrollment
    SELECT "YearClassId" INTO v_YearClassId 
    FROM "YearClassStudent" 
    WHERE "Id" = "p_YearClassStudentId";

    -- Get sum of charged class fees
    SELECT COALESCE(SUM("ChargedAmount"), 0) INTO v_TotalCharged
    FROM "YearClassFee"
    WHERE "YearClassId" = v_YearClassId;

    -- Get concessions
    SELECT COALESCE(SUM("Cencession"), 0) INTO v_TotalConcession
    FROM "StudentFeeConcession"
    WHERE "YearClassStudentId" = "p_YearClassStudentId";

    -- Get paid fees
    v_TotalPaid := "fn_GetStudentTotalPaidFee"("p_YearClassStudentId");

    RETURN (v_TotalCharged - v_TotalConcession - v_TotalPaid);
END;
$$ LANGUAGE plpgsql;

-- View: Student Dashboard Details
CREATE OR REPLACE VIEW "vStudentDashboardDetails" AS
SELECT 
    ycs."Id" AS "YearClassStudentId",
    s."Id" AS "StudentId",
    s."StudentNo",
    u."FirstName",
    u."LastName",
    u."Gender",
    c."ClassName",
    c."ClassNumber",
    ycs."RollNo",
    s."FatherName",
    s."FatherPhoneNo",
    "fn_GetStudentTotalPaidFee"(ycs."Id") AS "PaidAmount",
    "fn_GetStudentFeeBalance"(ycs."Id") AS "BalanceAmount",
    s."Active"
FROM "YearClassStudent" ycs
INNER JOIN "Student" s ON ycs."StudentId" = s."Id"
INNER JOIN "User" u ON s."UserId" = u."Id"
INNER JOIN "YearClass" yc ON ycs."YearClassId" = yc."Id"
INNER JOIN "ClassStd" c ON yc."ClassId" = c."Id";

-- View: Printable Fee Receipt View
CREATE OR REPLACE VIEW "vFeeReceiptDetails" AS
SELECT 
    receipt."Id" AS "ReceiptId",
    receipt."ReceiptNumber",
    receipt."CreatedDate" AS "ReceiptDate",
    ycs."Id" AS "YearClassStudentId",
    u."FirstName" || ' ' || u."LastName" AS "StudentName",
    c."ClassName",
    fee."FeeName",
    payment."Amount" AS "AmountPaid",
    payment."Concession" AS "ConcessionApplied",
    payment."Description" AS "PaymentDescription"
FROM "StudentPaymentReceipt" receipt
INNER JOIN "StudentPayment" payment ON receipt."StudentPaymentId" = payment."Id"
INNER JOIN "YearClassStudent" ycs ON receipt."YearClassStudentId" = ycs."Id"
INNER JOIN "Student" s ON ycs."StudentId" = s."Id"
INNER JOIN "User" u ON s."UserId" = u."Id"
INNER JOIN "YearClass" yc ON ycs."YearClassId" = yc."Id"
INNER JOIN "ClassStd" c ON yc."ClassId" = c."Id"
INNER JOIN "YearClassFee" ycf ON payment."YearClassFeeId" = ycf."Id"
INNER JOIN "FeeMaster" fee ON ycf."FeeId" = fee."Id";

-- Stored Procedure: Register Student (Transaction)
CREATE OR REPLACE PROCEDURE "sp_RegisterStudent"(
    "p_FirstName" text,
    "p_LastName" text,
    "p_DOB" timestamp with time zone,
    "p_Gender" integer,
    "p_MobileNo1" text,
    "p_Email" text,
    "p_FatherName" text,
    "p_FatherPhoneNo" text,
    "p_ClassStdId" integer,
    "p_AcademicYearId" integer,
    "p_SchoolId" integer,
    INOUT "p_NewStudentId" integer DEFAULT NULL
)
AS $$
DECLARE
    v_AddressId integer;
    v_UserId integer;
    v_YearClassId integer;
    v_MaxRollNo integer = 0;
BEGIN
    -- 1. Create Address
    INSERT INTO "Address" ("HouseNo", "StreetName", "LocationOrVillage", "State", "PinCode", "CreatedDate")
    VALUES ('--', 'College Road', 'City Campus', 'Karnataka', '560001', CURRENT_TIMESTAMP)
    RETURNING "Id" INTO v_AddressId;

    -- 2. Create User
    INSERT INTO "User" ("FirstName", "LastName", "DOB", "Gender", "AddressId", "MobileNo1", "MobileNo2", "Email", "Active", "CreatedDate")
    VALUES ("p_FirstName", "p_LastName", "p_DOB"::date, "p_Gender", v_AddressId, "p_MobileNo1", '', "p_Email", true, CURRENT_DATE)
    RETURNING "Id" INTO v_UserId;

    -- 3. Create Login User
    INSERT INTO "LoginUser" ("UserId", "UserName", "Password", "Active", "PasswordSalt")
    VALUES (v_UserId, LOWER("p_FirstName" || v_UserId::text), 'hashed_password_placeholder', true, 'salt');

    -- 4. Create Student
    INSERT INTO "Student" ("UserId", "StudentNo", "AdmissionDate", "FatherName", "FatherPhoneNo", "Active", "CreateDate", "SchoolId", "ClassStdId")
    VALUES (v_UserId, 'STU' || (1000 + v_UserId)::text, CURRENT_DATE, "p_FatherName", "p_FatherPhoneNo", true, CURRENT_TIMESTAMP, "p_SchoolId", "p_ClassStdId")
    RETURNING "Id" INTO "p_NewStudentId";

    -- 5. Find or Create YearClass
    SELECT "Id" INTO v_YearClassId FROM "YearClass" WHERE "YearId" = "p_AcademicYearId" AND "SchoolId" = "p_SchoolId" AND "ClassId" = "p_ClassStdId";
    
    IF v_YearClassId IS NULL THEN
        INSERT INTO "YearClass" ("YearId", "SchoolId", "ClassId") 
        VALUES ("p_AcademicYearId", "p_SchoolId", "p_ClassStdId")
        RETURNING "Id" INTO v_YearClassId;
    END IF;

    -- 6. Create YearClassStudent enrollment
    SELECT COALESCE(MAX("RollNo"), 0) INTO v_MaxRollNo FROM "YearClassStudent" WHERE "YearClassId" = v_YearClassId;

    INSERT INTO "YearClassStudent" ("YearClassId", "StudentId", "RollNo", "CreatedDate", "StatusId")
    VALUES (v_YearClassId, "p_NewStudentId", v_MaxRollNo + 1, CURRENT_TIMESTAMP, 1);
END;
$$ LANGUAGE plpgsql;

-- Stored Procedure: Mark Attendance
CREATE OR REPLACE PROCEDURE "sp_MarkAttendance"(
    "p_YearClassStudentId" integer,
    "p_Present" boolean,
    "p_EmployeeCode" text
)
AS $$
BEGIN
    INSERT INTO "Attendance" ("YearClassStudentId", "AttendanceDate", "Present", "EmployeeCode", "CreatedBy", "CreatedDate")
    VALUES ("p_YearClassStudentId", CURRENT_TIMESTAMP, "p_Present", "p_EmployeeCode", 1, CURRENT_TIMESTAMP);
END;
$$ LANGUAGE plpgsql;

-- Trigger Function: Student Deactivation
CREATE OR REPLACE FUNCTION fn_tr_Student_Deactivate()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW."Active" IS DISTINCT FROM OLD."Active" THEN
        UPDATE "User"
        SET "Active" = NEW."Active"
        WHERE "Id" = NEW."UserId";

        UPDATE "LoginUser"
        SET "Active" = NEW."Active"
        WHERE "UserId" = NEW."UserId";
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Bind Trigger: Deactivate corresponding records
CREATE TRIGGER tr_Student_Deactivate
AFTER UPDATE OF "Active" ON "Student"
FOR EACH ROW
EXECUTE FUNCTION fn_tr_Student_Deactivate();

-- Trigger Function: Payment Audit logging
CREATE OR REPLACE FUNCTION fn_tr_StudentPayment_Audit()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO "EditHistory" ("EditId", "AppModuleId", "Reason", "EditedBy", "EditedDate")
    VALUES (
        NEW."Id",
        15,
        'Recorded payment of ' || NEW."Amount"::text || ' with concession ' || NEW."Concession"::text,
        1,
        CURRENT_TIMESTAMP
    );
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Bind Trigger: Log Audit
CREATE TRIGGER tr_StudentPayment_Audit
AFTER INSERT OR UPDATE ON "StudentPayment"
FOR EACH ROW
EXECUTE FUNCTION fn_tr_StudentPayment_Audit();


-- =====================================================================
-- Populate Seed Data
-- =====================================================================

-- Academic Year
INSERT INTO "AcademicYear" ("YearName", "Description", "StartDate", "EndDate", "Active", "SortOrder", "CreatedDate")
VALUES ('2025-26', 'Academic Year 2025-2026', '2025-06-01', '2026-04-30', true, 1, CURRENT_TIMESTAMP);

-- School
INSERT INTO "School" ("SchoolCode", "SchoolName", "SchoolNameOtherLang", "Description", "ActiveAcademicYearId", "Medium")
VALUES ('COL001', 'Greenwood Science & Commerce College', 'ಗ್ರೀನ್‌ವುಡ್ ಕಾಲೇಜು', 'Premium Higher Secondary Institution', 1, 'English');

-- Classes
INSERT INTO "ClassStd" ("ClassNumber", "ClassName", "Location", "SortOrder") VALUES
(11, '1st PUC - Science', 'Science Block F1', 1),
(11, '1st PUC - Commerce', 'Commerce Block F2', 2),
(12, '2nd PUC - Science', 'Science Block S1', 3),
(12, '2nd PUC - Commerce', 'Commerce Block S2', 4);

-- Roles
INSERT INTO "Role" ("RoleName", "RoleCode", "Description") VALUES
('Administrator', 'ADMIN', 'Full control'),
('Teacher', 'TEACHER', 'Class and subject activities'),
('Student', 'STUDENT', 'Access portals');

-- Fee Master
INSERT INTO "FeeMaster" ("FeeName", "FeeDescription", "Active", "FeeCode", "FeeSubCode") VALUES
('Tuition Fee', 'Main academic fee', true, 'TUI', 'ACC'),
('Library Fee', 'Library maintenance fee', true, 'LIB', 'ACC'),
('Exam Fee', 'Term examinations fee', true, 'EXM', 'ACC');

-- Bind Year Classes
INSERT INTO "YearClass" ("YearId", "SchoolId", "ClassId") VALUES 
(1, 1, 1),
(1, 1, 3);

-- Map fees
INSERT INTO "YearClassFee" ("YearClassId", "FeeId", "ChargedAmount", "CreatedDate", "AllowConcession") VALUES
(1, 1, 45000.00, CURRENT_TIMESTAMP, true),
(1, 2, 5000.00, CURRENT_TIMESTAMP, false),
(2, 1, 48000.00, CURRENT_TIMESTAMP, true);

-- Subjects
INSERT INTO "Subject" ("SubjectName", "Description", "Active", "SubjectCode", "SortOrder") VALUES
('Physics', 'PUC Physics', true, 'PHY11', 1),
('Chemistry', 'PUC Chemistry', true, 'CHE11', 2),
('Mathematics', 'PUC Mathematics', true, 'MAT11', 3),
('Biology', 'PUC Biology', true, 'BIO11', 4);

-- Register initial students using call to Stored Procedure
CALL "sp_RegisterStudent"('Aarav', 'Sharma', '2008-05-15', 1, '9876543210', 'aarav.sharma@example.com', 'Rajesh Sharma', '9876543211', 1, 1, 1, NULL);
CALL "sp_RegisterStudent"('Ananya', 'Patel', '2008-09-22', 2, '9876543220', 'ananya.patel@example.com', 'Suresh Patel', '9876543221', 1, 1, 1, NULL);
CALL "sp_RegisterStudent"('Rohan', 'Das', '2007-12-10', 1, '9876543230', 'rohan.das@example.com', 'Amit Das', '9876543231', 3, 1, 1, NULL);

-- Add some payments for seed data (Student 1 pays 25000)
INSERT INTO "StudentPayment" ("YearClassStudentId", "YearClassFeeId", "Amount", "TransactionId", "Description", "Concession")
VALUES (1, 1, 25000.00, NULL, 'Partial Tuition Fee Payment', 0.00);

INSERT INTO "StudentPaymentReceipt" ("StudentPaymentId", "ReceiptMasterId", "ReceiptNumber", "YearClassStudentId", "CreatedBy", "CreatedDate")
VALUES (1, 1, 10001, 1, 1, CURRENT_TIMESTAMP);

-- Student 2 pays full tuition fee (45000) with a 2000 concession
INSERT INTO "StudentFeeConcession" ("YearClassStudentId", "YearClassFeeId", "Cencession", "CreatedBy", "CreatedDate")
VALUES (2, 1, 2000.00, 1, CURRENT_TIMESTAMP);

INSERT INTO "StudentPayment" ("YearClassStudentId", "YearClassFeeId", "Amount", "TransactionId", "Description", "Concession")
VALUES (2, 1, 43000.00, NULL, 'Full Tuition Fee Payment', 2000.00);

INSERT INTO "StudentPaymentReceipt" ("StudentPaymentId", "ReceiptMasterId", "ReceiptNumber", "YearClassStudentId", "CreatedBy", "CreatedDate")
VALUES (2, 1, 10002, 2, 1, CURRENT_TIMESTAMP);

-- Record initial attendance
CALL "sp_MarkAttendance"(1, true, 'EMP011');
CALL "sp_MarkAttendance"(2, true, 'EMP011');
CALL "sp_MarkAttendance"(3, false, 'EMP012');
