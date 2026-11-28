using Microsoft.AspNetCore.Mvc;
using RealEstate.Web.Services;
using RealEstate.Web.ViewModels;

namespace RealEstate.Web.Controllers;

public class PropertiesController : Controller
{
    private readonly ApiClient _apiClient;
    public PropertiesController(ApiClient apiClient) => _apiClient = apiClient;

    public async Task<IActionResult> Index(string? search, string? area, int? propertyTypeId, string? listingType, int? bedrooms, int? bathrooms, int? minSqft, int? maxSqft, decimal? minPrice, decimal? maxPrice, int page = 1)
    {
        var filter = new PropertyListViewModel { Search = search, Area = area, PropertyTypeId = propertyTypeId, ListingType = listingType, Bedrooms = bedrooms, Bathrooms = bathrooms, MinSqft = minSqft, MaxSqft = maxSqft, MinPrice = minPrice, MaxPrice = maxPrice, Page = page, PageSize = 12 };
        try { var model = await _apiClient.GetPropertiesAsync(filter); model.PropertyTypes = await _apiClient.GetAsync<List<PropertyTypeOptionViewModel>>("api/lookups/property-types") ?? []; return View(model); }
        catch (HttpRequestException) { filter.ApiUnavailable = true; return View(filter); }
    }

    public async Task<IActionResult> AreaGuide(string area, int page = 1)
    {
        if (string.IsNullOrWhiteSpace(area)) return BadRequest();

        var model = new AreaGuideViewModel
        {
            AreaName = area.Trim(),
            ImageUrl = GetAreaImage(area.Trim()),
            Page = Math.Max(1, page),
            PageSize = 12
        };

        try
        {
            var listings = await _apiClient.GetPropertiesAsync(new PropertyListViewModel
            {
                Area = model.AreaName,
                Page = model.Page,
                PageSize = model.PageSize
            });
            model.TotalListings = listings.Total;
            model.Properties = listings.Items;
        }
        catch (HttpRequestException)
        {
            model.ApiUnavailable = true;
        }

        return View(model);
    }

    private static string GetAreaImage(string area) => area.ToLowerInvariant() switch
    {
        "banani" => "/assets/banani.jpg",
        "bashundhara" => "/assets/bashundhara.jpg",
        "dhanmondi" => "/assets/dhanmondi.jpg",
        "gulshan" => "/assets/gulshan.jpg",
        "mirpur" => "/assets/mirpur.webp",
        "purbachal" => "/assets/purbachal.jpg",
        _ => "/assets/area.avif"
    };

    public async Task<IActionResult> Details(int id)
    {
        try { var property = await _apiClient.GetPropertyAsync(id); if (property is null) return NotFound();
            property.Reviews = await _apiClient.GetAsync<List<PropertyReviewViewModel>>($"api/properties/{id}/reviews") ?? [];
            var similar = await _apiClient.GetPropertiesAsync(new PropertyListViewModel { Area = property.Area, PageSize = 8 });
            property.SimilarProperties = similar.Items.Where(p => p.Id != id).Take(4).ToList();
            return View(property); }
        catch (HttpRequestException) { return NotFound(); }
    }

    public async Task<IActionResult> Compare(string? ids)
    {
        var model = new PropertyCompareViewModel();
        var propertyIds = (ids ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(value => int.TryParse(value, out var id) ? id : 0)
            .Where(id => id > 0)
            .Distinct()
            .Take(4)
            .ToList();

        try
        {
            foreach (var id in propertyIds)
            {
                var property = await _apiClient.GetPropertyAsync(id);
                if (property is not null) model.Properties.Add(property);
            }
        }
        catch (HttpRequestException)
        {
            model.ApiUnavailable = true;
        }

        return View(model);
    }

    public IActionResult RecentlySold() => View();

    public IActionResult VirtualTour(int id = 1) => View();

    public IActionResult Brochures() => View();

    public IActionResult PriceHistory(int? id) => View();

    public async Task<IActionResult> Timeline(int id = 1)
    {
        try { var property = await _apiClient.GetPropertyAsync(id); return property is null ? NotFound() : View(property); }
        catch (HttpRequestException) { return NotFound(); }
    }

    public async Task<IActionResult> Reviews(int id = 1)
    {
        try
        {
            var property = await _apiClient.GetPropertyAsync(id);
            if (property is null) return NotFound();
            property.Reviews = await _apiClient.GetAsync<List<PropertyReviewViewModel>>($"api/properties/{id}/reviews") ?? [];
            return View(property);
        }
        catch (HttpRequestException) { return NotFound(); }
    }
}
