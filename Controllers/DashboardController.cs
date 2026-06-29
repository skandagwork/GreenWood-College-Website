using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using college_project.Models;
using System.Data;

namespace college_project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly CollegeDbContext _context;

    public DashboardController(CollegeDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetStats()
    {
        var totalStudents = await _context.Students.CountAsync();
        var totalTeachers = await _context.Teachers.CountAsync();
        var totalClasses = await _context.ClassStds.CountAsync();
        var activeAcademicYears = await _context.AcademicYears.CountAsync(y => y.Active == true);
        
        var totalCollected = await _context.StudentPayments.SumAsync(p => (decimal?)p.Amount) ?? 0;

        decimal totalPending = 0;
        using (var command = _context.Database.GetDbConnection().CreateCommand())
        {
            command.CommandText = "SELECT COALESCE(SUM(\"fn_GetStudentFeeBalance\"(\"Id\")), 0) FROM \"YearClassStudent\"";
            await _context.Database.OpenConnectionAsync();
            var result = await command.ExecuteScalarAsync();
            if (result != DBNull.Value && result != null)
            {
                totalPending = Convert.ToDecimal(result);
            }
        }

        double attendanceRate = 0;
        var totalAttendance = await _context.Attendances.CountAsync();
        if (totalAttendance > 0)
        {
            var presentCount = await _context.Attendances.CountAsync(a => a.Present == true);
            attendanceRate = Math.Round((double)presentCount / totalAttendance * 100, 1);
        }

        // Get class-wise fee collections for charts
        var classCollections = await _context.VStudentDashboardDetails
            .GroupBy(s => s.ClassName)
            .Select(g => new
            {
                ClassName = g.Key,
                Paid = g.Sum(s => s.PaidAmount ?? 0),
                Balance = g.Sum(s => s.BalanceAmount ?? 0)
            })
            .ToListAsync();

        return Ok(new
        {
            TotalStudents = totalStudents,
            TotalTeachers = totalTeachers,
            TotalClasses = totalClasses,
            ActiveAcademicYears = activeAcademicYears,
            TotalCollected = totalCollected,
            TotalPending = totalPending,
            AttendanceRate = attendanceRate,
            ClassCollections = classCollections
        });
    }
}
