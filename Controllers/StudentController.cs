using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using college_project.Models;
using Npgsql;
using System.Data;

namespace college_project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly CollegeDbContext _context;

    public StudentController(CollegeDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetStudents()
    {
        var list = await _context.VStudentDashboardDetails.ToListAsync();
        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> CreateStudent([FromBody] RegisterStudentDto model)
    {
        try
        {
            var activeYear = await _context.AcademicYears.FirstOrDefaultAsync(y => y.Active == true);
            var school = await _context.Schools.FirstOrDefaultAsync();

            if (activeYear == null || school == null)
            {
                return BadRequest("No active academic year or school configuration found.");
            }

            var outputParam = new NpgsqlParameter
            {
                ParameterName = "NewStudentId",
                NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Integer,
                Direction = ParameterDirection.InputOutput,
                Value = DBNull.Value
            };

            await _context.Database.ExecuteSqlRawAsync(
                "CALL \"sp_RegisterStudent\"({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11})",
                model.FirstName ?? "",
                model.LastName ?? "",
                model.Dob.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(model.Dob, DateTimeKind.Utc) : model.Dob.ToUniversalTime(),
                model.Gender,
                model.MobileNo1 ?? "",
                model.Email ?? "",
                model.FatherName ?? "",
                model.FatherPhoneNo ?? "",
                model.ClassStdId,
                activeYear.Id,
                school.Id,
                outputParam
            );

            int newStudentId = (int)outputParam.Value;
            
            // Get student info to return
            var registeredStudent = await _context.VStudentDashboardDetails
                .FirstOrDefaultAsync(s => s.StudentId == newStudentId);

            return Ok(registeredStudent);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPost("{id}/toggle")]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
        if (student == null)
        {
            return NotFound("Student not found.");
        }

        student.Active = student.Active == true ? false : true;
        await _context.SaveChangesAsync();

        var updatedStudent = await _context.VStudentDashboardDetails
            .FirstOrDefaultAsync(s => s.StudentId == id);

        return Ok(updatedStudent);
    }

    [HttpGet("classes")]
    public async Task<IActionResult> GetClasses()
    {
        var classes = await _context.ClassStds.OrderBy(c => c.SortOrder).ToListAsync();
        return Ok(classes);
    }
}

public class RegisterStudentDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime Dob { get; set; }
    public int Gender { get; set; }
    public string MobileNo1 { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FatherName { get; set; } = string.Empty;
    public string FatherPhoneNo { get; set; } = string.Empty;
    public int ClassStdId { get; set; }
}
