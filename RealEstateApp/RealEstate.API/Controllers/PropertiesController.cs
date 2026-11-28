using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Properties.Dtos;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/properties")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _properties;
    private readonly IAppDbContext _db;
    private readonly IFileStorageService _storage;
    private readonly ILogger<PropertiesController> _logger;
    public PropertiesController(IPropertyService properties, IAppDbContext db, IFileStorageService storage, ILogger<PropertiesController> logger)
    { _properties = properties; _db = db; _storage = storage; _logger = logger; }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] PropertySearchDto filter, CancellationToken cancellationToken) =>
        Ok(await _properties.SearchAsync(filter, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDetails(int id, CancellationToken cancellationToken)
    {
        var property = await _properties.GetApprovedDetailsAsync(id, cancellationToken);
        return property is null ? NotFound() : Ok(property);
    }

    [Authorize(Roles = "Seller")]
    [HttpPost]
    public async Task<IActionResult> Create(SavePropertyDto request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating property listing for seller {SellerId}.", User.FindFirstValue(ClaimTypes.NameIdentifier));
        try
        {
            var id = await _properties.CreateAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, request, cancellationToken);
            _logger.LogInformation("Property listing {PropertyId} was created with pending approval.", id);
            return CreatedAtAction(nameof(GetDetails), new { id }, new { id, status = "Pending" });
        }
        catch (ArgumentException exception)
        {
            _logger.LogWarning(exception, "Property listing validation failed.");
            return BadRequest(new { message = exception.Message });
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Database rejected a new listing for seller {SellerId}.", User.FindFirstValue(ClaimTypes.NameIdentifier));
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "The listing could not be saved to the database. Check the API output for the database error, then retry." });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unexpected error while creating a property listing.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "The API encountered an unexpected error while saving the listing. Check the API output for details." });
        }
    }

    [Authorize(Roles = "Seller")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SavePropertyDto request, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _properties.UpdateAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!, request, cancellationToken);
            return updated ? NoContent() : NotFound();
        }
        catch (ArgumentException exception) { return BadRequest(new { message = exception.Message }); }
    }

    [Authorize(Roles = "Seller,Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _properties.DeleteAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            User.IsInRole("Admin"), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [Authorize(Roles = "Seller")]
    [HttpPost("{id:int}/images")]
    // Leave room for multipart boundaries and form headers in addition to the file itself.
    [RequestSizeLimit(11_000_000)]
    public async Task<IActionResult> UploadImage(int id, IFormFile file, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Uploading image for property {PropertyId}; bytes: {FileSize}.", id, file?.Length ?? 0);
        if (file is null || file.Length == 0) return BadRequest(new { message = "Choose an image to upload." });
        if (file.Length > 10 * 1024 * 1024) return BadRequest(new { message = "Image must be 10 MB or smaller." });
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var property = await _db.Properties.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id && p.SellerId == userId, cancellationToken);
        if (property is null) return NotFound();
        string url;
        try { await using var stream = file.OpenReadStream(); url = await _storage.SavePropertyImageAsync(stream, file.FileName, cancellationToken); }
        catch (ArgumentException error) { return BadRequest(new { message = error.Message }); }
        catch (DbUpdateException error)
        {
            _logger.LogError(error, "Database failed while saving an image for property {PropertyId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "The image file was received, but the database could not attach it to the listing. Check the API output." });
        }
        catch (Exception error)
        {
            _logger.LogError(error, "Unexpected error while saving an image for property {PropertyId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "The API could not finish saving the image. Check the API output for details." });
        }
        var image = new PropertyImage { PropertyId = id, ImageUrl = url, DisplayOrder = property.Images.Count, IsPrimary = property.Images.Count == 0 };
        _db.PropertyImages.Add(image);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Image {ImageId} saved for property {PropertyId}.", image.Id, id);
        return Created(url, new { image.Id, image.ImageUrl, image.IsPrimary, image.DisplayOrder });
    }

    [Authorize(Roles = "Seller")]
    [HttpDelete("{propertyId:int}/images/{imageId:int}")]
    public async Task<IActionResult> DeleteImage(int propertyId, int imageId, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var image = await _db.PropertyImages.Include(i => i.Property)
            .FirstOrDefaultAsync(i => i.Id == imageId && i.PropertyId == propertyId && i.Property!.SellerId == userId, cancellationToken);
        if (image is null) return NotFound();
        _db.PropertyImages.Remove(image);
        await _db.SaveChangesAsync(cancellationToken);
        await _storage.DeleteAsync(image.ImageUrl, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = "Seller")]
    [HttpPost("{id:int}/assets/{assetType}")]
    // The endpoint accepts files up to 50 MiB; multipart adds a small request envelope.
    [RequestSizeLimit(53_477_376)]
    public async Task<IActionResult> UploadAsset(int id, string assetType, IFormFile file, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Uploading {AssetType} for property {PropertyId}; bytes: {FileSize}.", assetType, id, file?.Length ?? 0);
        var isVideo = string.Equals(assetType, "video", StringComparison.OrdinalIgnoreCase) || string.Equals(assetType, "tour", StringComparison.OrdinalIgnoreCase);
        if (!isVideo && !string.Equals(assetType, "brochure", StringComparison.OrdinalIgnoreCase)) return BadRequest(new { message = "Asset type must be brochure, video, or tour." });
        if (file is null || file.Length == 0) return BadRequest(new { message = "Choose a file to upload." });
        if (file.Length > 50 * 1024 * 1024) return BadRequest(new { message = "File must be 50 MB or smaller." });
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == id && p.SellerId == userId, cancellationToken);
        if (property is null) return NotFound();
        string url;
        try { await using var stream = file.OpenReadStream(); url = await _storage.SavePropertyAssetAsync(stream, file.FileName, isVideo, cancellationToken); }
        catch (ArgumentException error) { return BadRequest(new { message = error.Message }); }
        catch (DbUpdateException error)
        {
            _logger.LogError(error, "Database failed while saving {AssetType} for property {PropertyId}.", assetType, id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "The file was received, but the database could not attach it to the listing. Check the API output." });
        }
        catch (Exception error)
        {
            _logger.LogError(error, "Unexpected error while saving {AssetType} for property {PropertyId}.", assetType, id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "The API could not finish saving this file. Check the API output for details." });
        }
        if (isVideo) property.VideoOrTourUrl = url; else property.BrochureUrl = url;
        property.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("{AssetType} saved for property {PropertyId}.", isVideo ? "Video" : "Brochure", id);
        return Ok(new { property.Id, Url = url, AssetType = isVideo ? "video" : "brochure" });
    }
}
