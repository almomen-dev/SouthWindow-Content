using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Buyer.Dtos;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace RealEstate.API.Controllers;

[ApiController]
[Authorize(Roles = "Buyer")]
[Route("api/buyer")]
public class BuyerController : ControllerBase
{
    private readonly IBuyerService _buyers;
    private readonly IDashboardService _dashboards;
    private readonly IAppDbContext _db;
    public BuyerController(IBuyerService buyers, IDashboardService dashboards, IAppDbContext db) { _buyers = buyers; _dashboards = dashboards; _db = db; }
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) => Ok(await _dashboards.GetBuyerAsync(UserId, cancellationToken));
    [HttpGet("favorites")]
    public async Task<IActionResult> Favorites(CancellationToken cancellationToken) => Ok(await _buyers.GetFavoritesAsync(UserId, cancellationToken));
    [HttpPost("favorites/{propertyId:int}")]
    public async Task<IActionResult> AddFavorite(int propertyId, CancellationToken cancellationToken) =>
        await _buyers.AddFavoriteAsync(UserId, propertyId, cancellationToken) ? NoContent() : NotFound(new { message = "Approved property was not found." });
    [HttpDelete("favorites/{propertyId:int}")]
    public async Task<IActionResult> RemoveFavorite(int propertyId, CancellationToken cancellationToken) =>
        await _buyers.RemoveFavoriteAsync(UserId, propertyId, cancellationToken) ? NoContent() : NotFound();
    [HttpGet("watchlist")]
    public async Task<IActionResult> Watchlist(CancellationToken cancellationToken) => Ok(await _buyers.GetWatchlistAsync(UserId, cancellationToken));
    [HttpPost("watchlist/{propertyId:int}")]
    public async Task<IActionResult> AddWatchlist(int propertyId, CancellationToken cancellationToken) =>
        await _buyers.AddWatchlistAsync(UserId, propertyId, cancellationToken) ? NoContent() : NotFound(new { message = "Approved property was not found." });
    [HttpGet("requirements")]
    public async Task<IActionResult> Requirements(CancellationToken cancellationToken) => Ok(await _buyers.GetRequirementsAsync(UserId, cancellationToken));
    [HttpPost("requirements")]
    public async Task<IActionResult> AddRequirement(CreateBuyerRequirementDto request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, new { id = await _buyers.AddRequirementAsync(UserId, request, cancellationToken) });
    [HttpGet("visits")]
    public async Task<IActionResult> Visits(CancellationToken cancellationToken) => Ok(await _buyers.GetBookingsAsync(UserId, cancellationToken));

    [HttpGet("area-alerts")]
    public async Task<IActionResult> AreaAlerts(CancellationToken ct) => Ok(await _db.AreaSubscriptions.AsNoTracking()
        .Where(a => a.UserId == UserId).Include(a => a.Location).OrderByDescending(a => a.CreatedAt)
        .Select(a => new { a.Id, a.LocationId, Area = a.Location!.AreaName, a.PropertyTypeFilter, a.PriceRangeFilter,
            a.EmailAlerts, a.SmsAlerts, a.PushAlerts, a.WeeklySummary, a.IsActive, a.CreatedAt }).ToListAsync(ct));

    [HttpPost("area-alerts")]
    public async Task<IActionResult> AddAreaAlert(CreateAreaAlertDto request, CancellationToken ct)
    {
        if (!await _db.Locations.AnyAsync(l => l.Id == request.LocationId, ct)) return BadRequest(new { message = "Location was not found." });
        var existingAlert = await _db.AreaSubscriptions.AsNoTracking()
            .FirstOrDefaultAsync(a => a.UserId == UserId && a.LocationId == request.LocationId && a.IsActive, ct);
        if (existingAlert is not null) return Ok(new { existingAlert.Id });
        var alert = new AreaSubscription { UserId = UserId, LocationId = request.LocationId,
            PropertyTypeFilter = request.PropertyTypeFilter, PriceRangeFilter = request.PriceRangeFilter,
            EmailAlerts = request.EmailAlerts, SmsAlerts = request.SmsAlerts, PushAlerts = request.PushAlerts,
            WeeklySummary = request.WeeklySummary };
        _db.AreaSubscriptions.Add(alert);
        await _db.SaveChangesAsync(ct);
        return StatusCode(StatusCodes.Status201Created, new { alert.Id });
    }

    [HttpDelete("area-alerts/{id:int}")]
    public async Task<IActionResult> RemoveAreaAlert(int id, CancellationToken ct)
    {
        var alert = await _db.AreaSubscriptions.FirstOrDefaultAsync(a => a.Id == id && a.UserId == UserId, ct);
        if (alert is null) return NotFound();
        _db.AreaSubscriptions.Remove(alert);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
    [HttpPost("visits")]
    public async Task<IActionResult> BookVisit(CreateVisitBookingDto request, CancellationToken cancellationToken)
    {
        try
        {
            var id = await _buyers.AddBookingAsync(UserId, User.FindFirstValue(ClaimTypes.Name) ?? "Buyer", User.FindFirstValue(ClaimTypes.Email) ?? "", request.Phone ?? "", request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }
        catch (ArgumentException exception) { return BadRequest(new { message = exception.Message }); }
    }

}

public sealed class CreateAreaAlertDto
{
    public int LocationId { get; set; }
    public string PropertyTypeFilter { get; set; } = "All";
    public string PriceRangeFilter { get; set; } = "All Prices";
    public bool EmailAlerts { get; set; } = true;
    public bool SmsAlerts { get; set; }
    public bool PushAlerts { get; set; } = true;
    public bool WeeklySummary { get; set; } = true;
}

[ApiController]
[Route("api/inquiries")]
public sealed class InquiriesController(IBuyerService buyers) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Create(CreateInquiryDto request, CancellationToken cancellationToken)
    {
        await buyers.CreateInquiryAsync(User.FindFirstValue(ClaimTypes.NameIdentifier), request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created);
    }
}
