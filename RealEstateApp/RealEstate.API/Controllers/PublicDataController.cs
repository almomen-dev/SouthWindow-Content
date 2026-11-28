using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/public")]
public class PublicDataController : ControllerBase
{
    private readonly IAppDbContext _context;
    public PublicDataController(IAppDbContext context) => _context = context;

    [HttpGet("home")]
    public async Task<IActionResult> Home()
    {
        var properties = await _context.Properties
            .AsNoTracking()
            .Where(property => property.ApprovalStatus == Domain.Enums.ApprovalStatus.Approved)
            .OrderByDescending(property => property.IsFeatured)
            .ThenByDescending(property => property.CreatedAt)
            .Take(8)
            .Select(property => new
            {
                property.Id,
                property.Title,
                property.Description,
                property.Price,
                ListingType = property.ListingType.ToString(),
                property.Bedrooms,
                property.Bathrooms,
                property.SizeSqft,
                Type = property.PropertyType!.Name,
                Area = property.Location!.AreaName,
                Image = property.Images.OrderByDescending(image => image.IsPrimary).Select(image => image.ImageUrl).FirstOrDefault()
            }).ToListAsync();

        var types = await _context.PropertyTypes.AsNoTracking()
            .OrderBy(type => type.DisplayOrder)
            .Select(type => new { type.Id, type.Name, Count = type.Properties.Count(property => property.ApprovalStatus == Domain.Enums.ApprovalStatus.Approved) })
            .ToListAsync();

        var locations = await _context.Locations.AsNoTracking()
            .OrderBy(location => location.AreaName)
            .Select(location => new { location.Id, location.AreaName, Listings = location.Properties.Count(property => property.ApprovalStatus == Domain.Enums.ApprovalStatus.Approved) })
            .ToListAsync();

        var testimonials = await _context.Testimonials.AsNoTracking()
            .Where(testimonial => testimonial.ModerationStatus == Domain.Enums.ModerationStatus.Published)
            .OrderByDescending(testimonial => testimonial.Rating)
            .Take(3)
            .Select(testimonial => new { testimonial.AuthorName, testimonial.LocationName, testimonial.ReviewText, testimonial.Rating })
            .ToListAsync();

        return Ok(new { properties, types, locations, testimonials });
    }
}
