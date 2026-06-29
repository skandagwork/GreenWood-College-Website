using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using college_project.Models;
using System.Data;

namespace college_project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FeeController : ControllerBase
{
    private readonly CollegeDbContext _context;

    public FeeController(CollegeDbContext context)
    {
        _context = context;
    }

    [HttpGet("receipts")]
    public async Task<IActionResult> GetReceipts()
    {
        var list = await _context.VFeeReceiptDetails.ToListAsync();
        return Ok(list);
    }

    [HttpPost("pay")]
    public async Task<IActionResult> PayFee([FromBody] PayFeeDto model)
    {
        try
        {
            var ycs = await _context.YearClassStudents.FirstOrDefaultAsync(y => y.Id == model.YearClassStudentId);
            if (ycs == null)
            {
                return NotFound("Student enrollment not found.");
            }

            // Find Tuition Fee for this student's class
            var ycf = await _context.YearClassFees.FirstOrDefaultAsync(f => f.YearClassId == ycs.YearClassId);
            if (ycf == null)
            {
                return BadRequest("No fee structure mapped for this class standard.");
            }

            // Save the payment
            var payment = new StudentPayment
            {
                YearClassStudentId = model.YearClassStudentId,
                YearClassFeeId = ycf.Id,
                Amount = model.Amount,
                Concession = model.Concession,
                Description = model.Description ?? "Tuition fee payment"
            };

            _context.StudentPayments.Add(payment);
            await _context.SaveChangesAsync(); // Fires tr_StudentPayment_Audit trigger here

            // Generate receipt
            var receiptCount = await _context.StudentPaymentReceipts.CountAsync();
            var receipt = new StudentPaymentReceipt
            {
                StudentPaymentId = payment.Id,
                ReceiptMasterId = 1,
                ReceiptNumber = 10000 + receiptCount + 1,
                YearClassStudentId = model.YearClassStudentId,
                CreatedBy = 1,
                CreatedDate = DateTime.Now
            };

            _context.StudentPaymentReceipts.Add(receipt);
            await _context.SaveChangesAsync();

            // Fetch details from the vFeeReceiptDetails View
            var receiptDetails = await _context.VFeeReceiptDetails
                .FirstOrDefaultAsync(r => r.ReceiptId == receipt.Id);

            return Ok(receiptDetails);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("audits")]
    public async Task<IActionResult> GetAudits()
    {
        var audits = await _context.EditHistories
            .OrderByDescending(a => a.EditedDate)
            .Take(50)
            .ToListAsync();
        return Ok(audits);
    }
}

public class PayFeeDto
{
    public int YearClassStudentId { get; set; }
    public decimal Amount { get; set; }
    public decimal Concession { get; set; }
    public string? Description { get; set; }
}
