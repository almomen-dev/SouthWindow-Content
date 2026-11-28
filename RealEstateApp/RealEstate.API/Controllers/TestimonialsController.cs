using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Testimonials.Dtos;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Enums;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.API.Controllers;

[ApiController, Route("api/testimonials")]
public sealed class TestimonialsController(IAppDbContext db) : ControllerBase
{
    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await db.Testimonials.AsNoTracking()
        .Where(t => t.ModerationStatus == ModerationStatus.Published).OrderByDescending(t => t.CreatedAt)
        .Select(t => new TestimonialDto(t.Id, t.IsAnonymous ? "Verified Customer" : t.AuthorName, t.LocationName, t.ReviewText, t.Rating, t.CreatedAt)).ToListAsync(ct));

    [Authorize, HttpPost]
    public async Task<IActionResult> Submit(SubmitTestimonialDto request, CancellationToken ct)
    {
        var item = new Testimonial { UserId = User.FindFirstValue(ClaimTypes.NameIdentifier), AuthorName = request.AuthorName.Trim(),
            LocationName = request.LocationName.Trim(), PropertyName = request.PropertyName.Trim(), Rating = request.Rating,
            ReviewText = request.ReviewText.Trim(), ModerationStatus = ModerationStatus.Pending };
        db.Testimonials.Add(item);
        await db.SaveChangesAsync(ct);
        return StatusCode(StatusCodes.Status201Created, new { item.Id, status = item.ModerationStatus.ToString() });
    }

    [Authorize(Roles = "Admin"), HttpGet("pending")]
    public async Task<IActionResult> Pending(CancellationToken ct) => Ok(await db.Testimonials.AsNoTracking()
        .Where(t => t.ModerationStatus == ModerationStatus.Pending).OrderBy(t => t.CreatedAt).ToListAsync(ct));

    [Authorize(Roles = "Admin"), HttpPatch("{id:int}/moderation")]
    public async Task<IActionResult> Moderate(int id, [FromBody] ModerateTestimonialRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<ModerationStatus>(request.Status, true, out var status) || status == ModerationStatus.Pending)
            return BadRequest(new { message = "Status must be Published, Rejected or Spam." });
        var item = await db.Testimonials.FindAsync([id], ct);
        if (item is null) return NotFound();
        item.ModerationStatus = status;
        item.AdminNotes = request.Note;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}

public sealed record ModerateTestimonialRequest(string Status, string? Note);
