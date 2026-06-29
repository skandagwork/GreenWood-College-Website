using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using college_project.Models;
using Npgsql;
using System.Data;

namespace college_project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendanceController : ControllerBase
{
    private readonly CollegeDbContext _context;

    public AttendanceController(CollegeDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAttendance()
    {
        var list = await _context.Attendances
            .OrderByDescending(a => a.AttendanceDate)
            .Take(100)
            .ToListAsync();
        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> MarkAttendance([FromBody] MarkAttendanceDto model)
    {
        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                "CALL \"sp_MarkAttendance\"({0}, {1}, {2})",
                model.YearClassStudentId,
                model.Present,
                model.EmployeeCode ?? "EMP_SYS"
            );

            return Ok(new { Message = "Attendance recorded successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}

public class MarkAttendanceDto
{
    public int YearClassStudentId { get; set; }
    public bool Present { get; set; }
    public string? EmployeeCode { get; set; }
}
