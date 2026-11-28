using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Events.Dtos;
using RealEstate.Domain.Entities;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.API.Controllers;

[ApiController, Route("api/events")]
public sealed class EventsController(IAppDbContext db) : ControllerBase
{
    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await db.Events.AsNoTracking().Where(e => e.IsActive)
        .OrderBy(e => e.EventDate).Select(e => new EventDto(e.Id, e.Title, e.Description, e.Location, e.EventDate,
            e.BannerImageUrl, e.Registrations.Count)).ToListAsync(ct));

    [AllowAnonymous, HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct)
    {
        var item = await db.Events.AsNoTracking().Where(e => e.Id == id && e.IsActive)
            .Select(e => new EventDto(e.Id, e.Title, e.Description, e.Location, e.EventDate, e.BannerImageUrl, e.Registrations.Count)).FirstOrDefaultAsync(ct);
        return item is null ? NotFound() : Ok(item);
    }

    [AllowAnonymous, HttpPost("{id:int}/registrations")]
    public async Task<IActionResult> Register(int id, RegisterForEventDto request, CancellationToken ct)
    {
        var item = await db.Events.FirstOrDefaultAsync(e => e.Id == id && e.IsActive && e.EventDate > DateTime.UtcNow, ct);
        if (item is null) return NotFound(new { message = "Upcoming event was not found." });
        var code = $"EV-{Guid.NewGuid():N}"[..11].ToUpperInvariant();
        var registration = new EventRegistration { EventId = id, UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            FullName = request.FullName.Trim(), Email = request.Email.Trim(), Phone = request.Phone.Trim(),
            AreasOfInterest = request.AreasOfInterest.Trim(), RegistrationCode = code };
        db.EventRegistrations.Add(registration);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get), new { id }, new EventRegistrationDto(code, id, item.Title, item.EventDate, item.Location, registration.RegisteredAt));
    }

    [Authorize(Roles = "Admin"), HttpPost]
    public async Task<IActionResult> Create([FromBody] Event item, CancellationToken ct)
    {
        item.Id = 0;
        db.Events.Add(item);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }
}
