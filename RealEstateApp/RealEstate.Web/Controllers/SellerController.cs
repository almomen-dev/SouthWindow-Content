using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RealEstate.Web.Services;
using RealEstate.Web.ViewModels;

namespace RealEstate.Web.Controllers;

[Authorize(Roles = "Seller")]
public class SellerController : Controller
{
    private readonly ApiClient _api;
    private readonly ILogger<SellerController> _logger;
    public SellerController(ApiClient api, ILogger<SellerController> logger)
    {
        _api = api;
        _logger = logger;
    }

    public async Task<IActionResult> Dashboard()
    {
        var model = await _api.GetAsync<SellerDashboardViewModel>("api/seller/dashboard") ?? new SellerDashboardViewModel();
        var listings = await _api.GetAsync<List<SellerListingViewModel>>("api/seller/properties") ?? [];
        model.ChartListings = listings;
        model.RecentListings = listings.OrderByDescending(item => item.CreatedAt).Take(4).ToList();
        model.TotalListings = listings.Count;
        model.TotalViews = listings.Sum(item => item.ViewsCount);
        model.UpcomingVisits = (await _api.GetAsync<List<SellerVisitViewModel>>("api/seller/visits") ?? [])
            .Where(v => v.VisitDate >= DateTime.Today).OrderBy(v => v.VisitDate).Take(4).ToList();
        return View(model);
    }

    public async Task<IActionResult> Performance()
    {
        var listings = await _api.GetAsync<List<SellerListingViewModel>>("api/seller/properties") ?? [];
        var inquiries = await _api.GetAsync<List<SellerInquiryViewModel>>("api/seller/inquiries") ?? [];
        var leadsByProperty = inquiries.Where(item => item.PropertyId.HasValue)
            .GroupBy(item => item.PropertyId!.Value).ToDictionary(group => group.Key, group => group.Count());
        var model = new SellerPerformanceViewModel
        {
            TotalListings = listings.Count,
            ApprovedListings = listings.Count(item => string.Equals(item.Status, "Approved", StringComparison.OrdinalIgnoreCase)),
            PendingListings = listings.Count(item => string.Equals(item.Status, "Pending", StringComparison.OrdinalIgnoreCase)),
            TotalViews = listings.Sum(item => item.ViewsCount),
            TotalLeads = inquiries.Count,
            Listings = listings.OrderByDescending(item => item.ViewsCount).Select(item => new SellerPerformanceListingViewModel
            {
                Id = item.Id,
                Title = item.Title,
                Area = item.Area,
                Status = item.Status,
                Views = item.ViewsCount,
                Leads = leadsByProperty.GetValueOrDefault(item.Id),
                Price = item.Price
            }).ToList()
        };
        return View(model);
    }

    public async Task<IActionResult> Listings()
        => View(await _api.GetAsync<List<SellerListingViewModel>>("api/seller/properties") ?? []);

    public async Task<IActionResult> VisitBookings()
        => View(await _api.GetAsync<List<SellerVisitViewModel>>("api/seller/visits") ?? []);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateVisitStatus(int id, string status)
    {
        var result = await _api.UpdateVisitStatusAsync(id, status);
        TempData[result.Success ? "SellerSuccess" : "SellerError"] = result.Success ? $"Visit {status.ToLowerInvariant()}." : result.Error;
        return RedirectToAction(nameof(VisitBookings), new { portalNav = "seller" });
    }

    public async Task<IActionResult> Leads()
        => View(await _api.GetAsync<List<SellerInquiryViewModel>>("api/seller/inquiries") ?? []);

    [HttpGet]
    public async Task<IActionResult> Media(string type = "brochure", int? propertyId = null)
    {
        var model = new SellerMediaUploadViewModel
        {
            Listings = await _api.GetAsync<List<SellerListingViewModel>>("api/seller/properties") ?? [],
            AssetType = type is "video" or "tour" or "image" ? type : "brochure",
            PropertyId = propertyId ?? 0
        };
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(300_000_000)]
    public async Task<IActionResult> Media(SellerMediaUploadViewModel model)
    {
        if (model.AssetType is not ("image" or "brochure" or "video" or "tour"))
            ModelState.AddModelError(nameof(model.AssetType), "Choose a supported media type.");
        if (model.AssetType == "image")
        {
            if (model.Photos.Count == 0) ModelState.AddModelError(nameof(model.Photos), "Choose at least one photo.");
            if (model.Photos.Count > 20) ModelState.AddModelError(nameof(model.Photos), "Upload no more than 20 photos at once.");
            if (model.Photos.Any(photo => !new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(Path.GetExtension(photo.FileName), StringComparer.OrdinalIgnoreCase)))
                ModelState.AddModelError(nameof(model.Photos), "Photos must be JPG, PNG, or WebP files.");
            if (model.Photos.Any(photo => photo.Length > 10 * 1024 * 1024)) ModelState.AddModelError(nameof(model.Photos), "Each photo must be 10 MB or smaller.");
        }
        else
        {
            if (model.File is null || model.File.Length == 0) ModelState.AddModelError(nameof(model.File), "Select a file to upload.");
            if (model.File?.Length > (model.AssetType == "brochure" ? 10 : 50) * 1024 * 1024)
                ModelState.AddModelError(nameof(model.File), "The selected file exceeds the allowed size.");
            var extension = model.File is null ? string.Empty : Path.GetExtension(model.File.FileName);
            if (model.AssetType == "brochure" && !string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError(nameof(model.File), "Brochures must be PDF files.");
            if ((model.AssetType is "video" or "tour") && !new[] { ".mp4", ".webm", ".mov" }.Contains(extension, StringComparer.OrdinalIgnoreCase))
                ModelState.AddModelError(nameof(model.File), "Videos must be MP4, WebM, or MOV files.");
        }
        if (!ModelState.IsValid)
        {
            model.Listings = await _api.GetAsync<List<SellerListingViewModel>>("api/seller/properties") ?? [];
            return View(model);
        }
        var errors = new List<string>();
        if (model.AssetType == "image")
        {
            foreach (var photo in model.Photos.Where(photo => photo.Length > 0))
            {
                try
                {
                    var result = await _api.UploadSellerAssetAsync(model.PropertyId, "image", photo);
                    if (!result.Success) errors.Add($"{Path.GetFileName(photo.FileName)}: {result.Error}");
                }
                catch (Exception exception)
                {
                    _logger.LogError(exception, "Photo upload failed for listing {PropertyId} ({FileName}).", model.PropertyId, Path.GetFileName(photo.FileName));
                    errors.Add($"{Path.GetFileName(photo.FileName)} could not be uploaded.");
                }
            }
        }
        else
        {
            try
            {
                var result = await _api.UploadSellerAssetAsync(model.PropertyId, model.AssetType, model.File!);
                if (!result.Success) errors.Add(result.Error ?? "Upload failed.");
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "{AssetType} upload failed for listing {PropertyId}.", model.AssetType, model.PropertyId);
                errors.Add("The selected file could not be uploaded. Check that the API is running, then retry.");
            }
        }
        TempData[errors.Count == 0 ? "SellerSuccess" : "SellerError"] = errors.Count == 0 ? "Property media saved." : string.Join(" ", errors);
        return RedirectToAction(nameof(Media), new { type = model.AssetType, portalNav = "seller" });
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
        => View(await _api.GetAsync<SellerProfileViewModel>("api/seller/profile") ?? new SellerProfileViewModel
        {
            FullName = User.Identity?.Name ?? string.Empty,
            Email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty
        });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(SellerProfileViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await _api.UpdateSellerProfileAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Your profile could not be updated.");
            return View(model);
        }
        TempData["SellerSuccess"] = "Your seller profile has been updated.";
        return RedirectToAction(nameof(Profile), new { portalNav = "seller" });
    }

    [HttpGet]
    public async Task<IActionResult> CreateListing()
    {
        var model = await LoadListingLookupsAsync(new SellerCreateListingViewModel());
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateListing(SellerCreateListingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(value => value.Errors).Select(error => error.ErrorMessage)
                .Where(message => !string.IsNullOrWhiteSpace(message)).ToArray();
            return BadRequest(new { message = errors.FirstOrDefault() ?? "Please check the property details and try again.", errors });
        }

        int? propertyId;
        string? createError;
        try { (propertyId, createError) = await _api.CreatePropertyAsync(model); }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "Property API request failed while creating a listing.");
            return StatusCode(503, new { message = "The property service is unavailable. Check that the API is running, then retry." });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unexpected error while creating a property listing.");
            return StatusCode(500, new { message = "The listing could not be saved because of a server error. Please retry." });
        }
        if (!propertyId.HasValue)
        {
            _logger.LogWarning("Property API rejected listing submission: {Error}", createError);
            return BadRequest(new { message = createError ?? "The property could not be saved." });
        }

        _logger.LogInformation("Listing {PropertyId} created; media uploads will be sent individually.", propertyId.Value);
        TempData["SellerSuccess"] = "Your property and selected media were saved and the listing was submitted for review.";
        return Ok(new { propertyId = propertyId.Value, message = "Property details saved." });
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(53_477_376)]
    public async Task<IActionResult> UploadListingMedia(int propertyId, string assetType, IFormFile? file)
    {
        if (propertyId <= 0) return BadRequest(new { message = "Save the property details before uploading media." });
        if (file is null || file.Length == 0) return BadRequest(new { message = "Choose a file to upload." });
        var isImage = string.Equals(assetType, "image", StringComparison.OrdinalIgnoreCase);
        var isBrochure = string.Equals(assetType, "brochure", StringComparison.OrdinalIgnoreCase);
        var isVideo = string.Equals(assetType, "video", StringComparison.OrdinalIgnoreCase);
        if (!isImage && !isBrochure && !isVideo) return BadRequest(new { message = "Choose a supported media type." });
        var extension = Path.GetExtension(file.FileName);
        var allowed = isImage ? new[] { ".jpg", ".jpeg", ".png", ".webp" } : isBrochure ? new[] { ".pdf" } : new[] { ".mp4", ".webm", ".mov" };
        var maxSize = isVideo ? 50L * 1024 * 1024 : 10L * 1024 * 1024;
        if (!allowed.Contains(extension, StringComparer.OrdinalIgnoreCase)) return BadRequest(new { message = "This file type is not supported." });
        if (file.Length > maxSize) return BadRequest(new { message = $"This file exceeds the {maxSize / (1024 * 1024)} MB limit." });
        try
        {
            var result = await _api.UploadSellerAssetAsync(propertyId, assetType, file);
            return result.Success ? Ok(new { success = true }) : BadRequest(new { message = result.Error ?? "Upload failed." });
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "Media upload request failed for listing {PropertyId} ({AssetType}).", propertyId, assetType);
            return StatusCode(503, new { message = "The property service disconnected during upload. The listing is saved; retry from Property Media." });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unexpected media upload failure for listing {PropertyId} ({AssetType}).", propertyId, assetType);
            return StatusCode(500, new { message = "This file could not be uploaded. The listing is saved; retry from Property Media." });
        }
    }

    private async Task<SellerCreateListingViewModel> LoadListingLookupsAsync(SellerCreateListingViewModel model)
    {
        model.PropertyTypes = await _api.GetAsync<List<PropertyTypeOptionViewModel>>("api/lookups/property-types") ?? [];
        model.Locations = await _api.GetAsync<List<LocationOptionViewModel>>("api/lookups/locations") ?? [];
        model.ApiUnavailable = model.PropertyTypes.Count == 0 || model.Locations.Count == 0;
        return model;
    }

    [HttpGet]
    public async Task<IActionResult> EditListing(int id)
    {
        var listings = await _api.GetAsync<List<SellerListingViewModel>>("api/seller/properties");
        var ownedListing = listings?.FirstOrDefault(item => item.Id == id);
        if (ownedListing is null) return NotFound();
        var details = await _api.GetPropertyAsync(id);
        if (details is null) return NotFound();
        var model = new SellerEditListingViewModel
        {
            Id = id, Title = details.Title, Description = details.Description, ListingType = details.ListingType,
            Address = details.Address, Bedrooms = details.Bedrooms, Bathrooms = details.Bathrooms,
            ParkingSpaces = details.ParkingSpaces, SizeSqft = details.SizeSqft, Price = details.Price,
            ConditionStatus = details.ConditionStatus, PriceType = details.PriceType,
            FloorLevel = details.FloorLevel, TotalFloors = details.TotalFloors,
            HasBalcony = details.HasBalcony, HasGarden = details.HasGarden, HasPool = details.HasPool,
            HasSecurity = details.HasSecurity, HasElevator = details.HasElevator, IsFurnished = details.IsFurnished,
            HasParking = details.HasParking, HasCctv = details.HasCctv
        };
        await LoadEditLookupsAsync(model, details.Type, details.Area, details.City);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditListing(SellerEditListingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadEditLookupsAsync(model);
            return View(model);
        }
        var result = await _api.UpdatePropertyAsync(model.Id, model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "The listing could not be updated.");
            await LoadEditLookupsAsync(model);
            return View(model);
        }
        TempData["SellerSuccess"] = "Your listing was updated and resubmitted for review.";
        return RedirectToAction(nameof(Listings), new { portalNav = "seller" });
    }

    private async Task LoadEditLookupsAsync(SellerEditListingViewModel model, string? typeName = null, string? areaName = null, string? city = null)
    {
        model.PropertyTypes = await _api.GetAsync<List<PropertyTypeOptionViewModel>>("api/lookups/property-types") ?? [];
        model.Locations = await _api.GetAsync<List<LocationOptionViewModel>>("api/lookups/locations") ?? [];
        if (model.PropertyTypeId <= 0 && !string.IsNullOrWhiteSpace(typeName))
            model.PropertyTypeId = model.PropertyTypes.FirstOrDefault(x => x.Name.Equals(typeName, StringComparison.OrdinalIgnoreCase))?.Id ?? 0;
        if (model.LocationId <= 0 && !string.IsNullOrWhiteSpace(areaName))
            model.LocationId = model.Locations.FirstOrDefault(x => x.AreaName.Equals(areaName, StringComparison.OrdinalIgnoreCase)
                && (string.IsNullOrWhiteSpace(city) || x.City.Equals(city, StringComparison.OrdinalIgnoreCase)))?.Id ?? 0;
    }

    public IActionResult NewSellers() => View();

    public IActionResult DeveloperProgress() => View();
}
