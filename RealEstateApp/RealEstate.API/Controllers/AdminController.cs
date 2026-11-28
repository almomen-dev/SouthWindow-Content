using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Properties.Dtos;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Domain.Enums;
using RealEstate.Infrastructure.Persistence.Identity;

namespace RealEstate.API.Controllers;

[ApiController, Authorize(Roles = "Admin"), Route("api/admin")]
public sealed class AdminController(IAppDbContext db, IDashboardService dashboards, IPropertyService properties,
    UserManager<ApplicationUser> users) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken ct) => Ok(await dashboards.GetAdminAsync(ct));

    [HttpGet("properties")]
    public async Task<IActionResult> Properties([FromQuery] string? status, CancellationToken ct)
    {
        var query = db.Properties.AsNoTracking().Include(p => p.PropertyType).Include(p => p.Location).AsQueryable();
        if (Enum.TryParse<ApprovalStatus>(status, true, out var parsed)) query = query.Where(p => p.ApprovalStatus == parsed);
        return Ok(await query.OrderByDescending(p => p.CreatedAt).Select(p => new { p.Id, p.Title, p.Price, Status = p.ApprovalStatus.ToString(), p.SellerId,
            Type = p.PropertyType!.Name, Area = p.Location!.AreaName }).ToListAsync(ct));
    }

    [HttpPatch("properties/{id:int}/moderation")]
    public async Task<IActionResult> Moderate(int id, ModeratePropertyDto request, CancellationToken ct) =>
        await properties.ModerateAsync(id, request.Status, request.Note, ct) ? NoContent() : NotFound();

    [HttpGet("users")]
    public async Task<IActionResult> Users(CancellationToken ct) => Ok(await users.Users.AsNoTracking().OrderByDescending(u => u.JoinedAt)
        .Select(u => new { u.Id, u.FullName, u.Email, u.PhoneNumber, u.City, Status = u.AccountStatus.ToString(), u.IsVerified, u.JoinedAt }).ToListAsync(ct));

    [HttpPatch("users/{id}/status")]
    public async Task<IActionResult> SetUserStatus(string id, [FromBody] SetAccountStatusRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<AccountStatus>(request.Status, true, out var status)) return BadRequest(new { message = "Invalid account status." });
        var user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();
        user.AccountStatus = status;
        var result = await users.UpdateAsync(user);
        return result.Succeeded ? NoContent() : BadRequest(result.Errors.Select(e => e.Description));
    }
}

public sealed record SetAccountStatusRequest(string Status);
