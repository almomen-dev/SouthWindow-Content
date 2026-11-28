using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Enums;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.API.Controllers;

[ApiController, Route("api/properties/{propertyId:int}/reviews")]
public sealed class ReviewsController(IAppDbContext db) : ControllerBase
{
    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> List(int propertyId, CancellationToken ct)
    {
        if (!await db.Properties.AnyAsync(p => p.Id == propertyId && p.ApprovalStatus == ApprovalStatus.Approved, ct)) return NotFound();
        return Ok(await db.Reviews.AsNoTracking().Where(r => r.PropertyId == propertyId && !r.IsReported)
            .OrderByDescending(r => r.CreatedAt).Select(r => new { r.Id, r.OverallRating, r.LocationRating, r.ValueRating,
                r.ConditionRating, r.LegalRating, r.Comment, r.SellerReply, r.HelpfulCount, r.CreatedAt }).ToListAsync(ct));
    }

    [Authorize(Roles = "Buyer"), HttpPost]
    public async Task<IActionResult> Create(int propertyId, CreateReviewRequest request, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (!await db.Properties.AnyAsync(p => p.Id == propertyId && p.ApprovalStatus == ApprovalStatus.Approved, ct)) return NotFound();
        if (await db.Reviews.AnyAsync(r => r.PropertyId == propertyId && r.UserId == userId, ct))
            return Conflict(new { message = "You have already reviewed this property." });
        var review = new Review { PropertyId = propertyId, UserId = userId, OverallRating = request.OverallRating,
            LocationRating = request.LocationRating, ValueRating = request.ValueRating, ConditionRating = request.ConditionRating,
            LegalRating = request.LegalRating, Comment = request.Comment.Trim() };
        db.Reviews.Add(review);
        await db.SaveChangesAsync(ct);
        return StatusCode(StatusCodes.Status201Created, new { review.Id });
    }
}

public sealed record CreateReviewRequest([Range(1, 5)] int OverallRating, [Range(typeof(decimal), "1", "5")] decimal LocationRating,
    [Range(typeof(decimal), "1", "5")] decimal ValueRating, [Range(typeof(decimal), "1", "5")] decimal ConditionRating,
    [Range(typeof(decimal), "1", "5")] decimal LegalRating, [Required, StringLength(2000)] string Comment);
