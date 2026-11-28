using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Seller.Dtos;
using RealEstate.Domain.Enums;
using RealEstate.Infrastructure.Persistence.Identity;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.API.Controllers;

[ApiController, Authorize(Roles = "Seller"), Route("api/seller")]
public sealed class SellerController(IAppDbContext db, IDashboardService dashboards, UserManager<ApplicationUser> users) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken ct) => Ok(await dashboards.GetSellerAsync(UserId, ct));

    [HttpGet("properties")]
    public async Task<IActionResult> Properties(CancellationToken ct) => Ok(await db.Properties.AsNoTracking()
        .Where(p => p.SellerId == UserId).Include(p => p.PropertyType).Include(p => p.Location).Include(p => p.Images)
        .OrderByDescending(p => p.CreatedAt).Select(p => new { p.Id, p.Title, p.Price, Status = p.ApprovalStatus.ToString(), p.ViewsCount, p.CreatedAt,
            Type = p.PropertyType!.Name, Area = p.Location!.AreaName, Image = p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault(),
            p.BrochureUrl, p.VideoOrTourUrl }).ToListAsync(ct));

    [HttpGet("inquiries")]
    public async Task<IActionResult> Inquiries(CancellationToken ct) => Ok(await db.Inquiries.AsNoTracking()
        .Where(i => i.SellerId == UserId).OrderByDescending(i => i.CreatedAt).Select(i => new { i.Id, i.PropertyId,
            PropertyTitle = i.Property == null ? "Property inquiry" : i.Property.Title, i.FullName, i.Email, i.Phone,
            i.Subject, i.Message, i.IsResolved, i.CreatedAt }).ToListAsync(ct));

    [HttpGet("visits")]
    public async Task<IActionResult> Visits(CancellationToken ct) => Ok(await db.VisitBookings.AsNoTracking()
        .Where(v => v.Property!.SellerId == UserId).OrderBy(v => v.VisitDate).Select(v => new { v.Id, v.PropertyId,
            PropertyTitle = v.Property!.Title, v.VisitorName, v.VisitorEmail, v.VisitorPhone, v.VisitDate, v.TimeSlot,
            Status = v.Status.ToString() }).ToListAsync(ct));

    [HttpGet("profile")]
    public async Task<IActionResult> Profile()
    {
        var user = await users.FindByIdAsync(UserId);
        return user is null ? NotFound() : Ok(new SellerProfileDto(user.FullName, user.Email ?? "", user.PhoneNumber, user.City, user.Bio, user.IsVerified));
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(UpdateSellerProfileRequest request)
    {
        var user = await users.FindByIdAsync(UserId);
        if (user is null) return NotFound();
        user.FullName = request.FullName.Trim();
        user.PhoneNumber = request.Phone?.Trim();
        user.City = request.City.Trim();
        user.Bio = request.Bio?.Trim();
        var result = await users.UpdateAsync(user);
        return result.Succeeded ? NoContent() : BadRequest(result.Errors.Select(e => e.Description));
    }

    [HttpPatch("visits/{id:int}/status")]
    public async Task<IActionResult> UpdateVisitStatus(int id, [FromBody] UpdateVisitStatusRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<BookingStatus>(request.Status, true, out var status) || status == BookingStatus.Pending)
            return BadRequest(new { message = "Status must be Confirmed, Cancelled or Completed." });
        var visit = await db.VisitBookings.Include(v => v.Property).FirstOrDefaultAsync(v => v.Id == id && v.Property!.SellerId == UserId, ct);
        if (visit is null) return NotFound();
        visit.Status = status;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("developer-projects")]
    public async Task<IActionResult> DeveloperProjects(CancellationToken ct) => Ok(await db.DeveloperProjects.AsNoTracking()
        .Where(p => p.DeveloperUserId == UserId).Include(p => p.Updates).OrderBy(p => p.ProjectName).ToListAsync(ct));

    [HttpPost("developer-projects/{id:int}/updates")]
    public async Task<IActionResult> AddProjectUpdate(int id, [FromBody] AddProjectUpdateRequest request, CancellationToken ct)
    {
        var project = await db.DeveloperProjects.Include(p => p.Updates).FirstOrDefaultAsync(p => p.Id == id && p.DeveloperUserId == UserId, ct);
        if (project is null) return NotFound();
        var update = new RealEstate.Domain.Entities.ProgressUpdate { DeveloperProjectId = id, Title = request.Title.Trim(),
            Description = request.Description.Trim(), MilestoneDateText = request.MilestoneDateText.Trim(),
            PhotoUrl = request.PhotoUrl, DisplayOrder = project.Updates.Count };
        db.ProgressUpdates.Add(update);
        await db.SaveChangesAsync(ct);
        return StatusCode(StatusCodes.Status201Created, new { update.Id });
    }
}

public sealed record UpdateSellerProfileRequest([Required, StringLength(150, MinimumLength = 2)] string FullName,
    [Phone, StringLength(30)] string? Phone, [Required, StringLength(100)] string City, [StringLength(1000)] string? Bio);
public sealed record UpdateVisitStatusRequest([Required] string Status);
public sealed record AddProjectUpdateRequest([Required, StringLength(150)] string Title,
    [Required, StringLength(2000)] string Description, [Required, StringLength(100)] string MilestoneDateText,
    [Url, StringLength(500)] string? PhotoUrl);
