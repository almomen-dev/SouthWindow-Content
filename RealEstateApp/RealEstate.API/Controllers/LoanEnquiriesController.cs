using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Domain.Entities;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.API.Controllers;

[ApiController, Route("api/loan-enquiries")]
public sealed class LoanEnquiriesController(IAppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateLoanEnquiryRequest request, CancellationToken ct)
    {
        var enquiry = new LoanEnquiry { UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            FullName = request.FullName.Trim(), Email = request.Email.Trim(), Phone = request.Phone.Trim(),
            LoanAmountRange = request.LoanAmountRange.Trim(), Message = request.Message?.Trim() };
        db.LoanEnquiries.Add(enquiry);
        await db.SaveChangesAsync(ct);
        return StatusCode(StatusCodes.Status201Created, new { enquiry.Id, enquiry.CreatedAt });
    }
}

public sealed record CreateLoanEnquiryRequest([Required, StringLength(150)] string FullName,
    [Required, EmailAddress] string Email, [Required, Phone] string Phone,
    [Required, StringLength(100)] string LoanAmountRange, [StringLength(2000)] string? Message);
