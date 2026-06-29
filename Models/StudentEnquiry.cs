using System;
using System.Collections.Generic;

namespace college_project.Models;

public partial class StudentEnquiry
{
    public int Id { get; set; }

    public int? UserEnquiryId { get; set; }

    public DateOnly? EnquiryDate { get; set; }

    public string? FatherName { get; set; }

    public string? MotherName { get; set; }

    public string? PlaceOfBirth { get; set; }

    public string? AadharNo { get; set; }

    public string? StudentPhoto { get; set; }

    public string? FatherAadharNo { get; set; }

    public string? MotherAadharNo { get; set; }

    public string? FatherPhoneNo { get; set; }

    public string? MotherPhoneNo { get; set; }

    public string? FatherEmail { get; set; }

    public string? MotherEmail { get; set; }

    public string? FatherPhoto { get; set; }

    public string? MotherPhoto { get; set; }

    public int? MotherTongue { get; set; }

    public int? TeachingMedium { get; set; }

    public int? CasteCategory { get; set; }

    public int? FatherCaste { get; set; }

    public int? MotherCaste { get; set; }

    public int? SpecialNeed { get; set; }

    public int? ExploitGroup { get; set; }

    public bool? PrevSchoolInfoExists { get; set; }

    public string? PrevSchoolName { get; set; }

    public int? PrevSyllabus { get; set; }

    public string? PrevSchoolDiceCode { get; set; }

    public int? PrevSchoolCategory { get; set; }

    public string? PrevSchoolAddress { get; set; }

    public string? EarlyLateAdmissionReason { get; set; }

    public bool? Active { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? CreatedBy { get; set; }

    public int? SchoolId { get; set; }

    public string? Caste { get; set; }

    public int? StatusId { get; set; }

    public int? AdmssionFor { get; set; }

    public string? Income { get; set; }

    public int? Relegion { get; set; }

    public int? ClassStdId { get; set; }

    public string? StudentCasteCertNo { get; set; }

    public string? FatherCasteCertNo { get; set; }

    public string? MotherCasteCertNo { get; set; }

    public bool? BplCardHolder { get; set; }

    public string? RationCardNumber { get; set; }
}
