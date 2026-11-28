using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using RealEstate.Web.ViewModels;

namespace RealEstate.Web.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    public ApiClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<AuthApiResponse?> LoginAsync(LoginViewModel model)
    {
        await AddBearerTokenAsync();
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", model);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<AuthApiResponse>();
    }

    public async Task RevokeAsync(ClaimsPrincipal principal)
    {
        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var refreshToken = principal.FindFirstValue("ApiRefreshToken");
        if (!string.IsNullOrWhiteSpace(userId) && !string.IsNullOrWhiteSpace(refreshToken))
        {
            try { await _httpClient.PostAsJsonAsync("api/auth/revoke", new { userId, refreshToken }); }
            catch (HttpRequestException) { }
        }
    }

    public async Task<(AuthApiResponse? User, string? Error)> RegisterAsync(RegisterViewModel model)
    {
        await AddBearerTokenAsync();
        var response = await _httpClient.PostAsJsonAsync("api/auth/register", model);
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<AuthApiResponse>(), null);

        var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        return (null, error?.Errors is { Count: > 0 } errors ? string.Join(" ", errors) : "Registration failed. Please review the details and try again.");
    }

    public async Task<HomePageViewModel> GetHomeAsync()
    {
        await AddBearerTokenAsync();
        return await _httpClient.GetFromJsonAsync<HomePageViewModel>("api/public/home") ?? new HomePageViewModel();
    }

    public async Task<(bool Success, string? Error)> FollowAreaAsync(int locationId)
    {
        await AddBearerTokenAsync();
        var request = new
        {
            LocationId = locationId,
            PropertyTypeFilter = "All",
            PriceRangeFilter = "All Prices",
            EmailAlerts = true,
            PushAlerts = true,
            WeeklySummary = true
        };
        using var response = await _httpClient.PostAsJsonAsync("api/buyer/area-alerts", request);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            if (!await RefreshApiTokenAsync())
                return (false, "Your buyer session needs refreshing. Please sign out and sign in again, then try following this area.");

            using var retry = await _httpClient.PostAsJsonAsync("api/buyer/area-alerts", request);
            if (retry.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return (false, "Your buyer session has expired. Please sign out and sign in again, then try following this area.");
            return retry.IsSuccessStatusCode ? (true, null) : (false, await ReadApiErrorAsync(retry));
        }
        return response.IsSuccessStatusCode ? (true, null) : (false, await ReadApiErrorAsync(response));
    }

    public async Task<(bool Success, string? Error)> UnfollowAreaAsync(int locationId)
    {
        var alerts = await GetAsync<List<BuyerAreaAlertViewModel>>("api/buyer/area-alerts");
        var alert = alerts?.FirstOrDefault(item => item.LocationId == locationId);
        if (alert is null) return (true, null);

        await AddBearerTokenAsync();
        using var response = await _httpClient.DeleteAsync($"api/buyer/area-alerts/{alert.Id}");
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            if (!await RefreshApiTokenAsync())
                return (false, "Your buyer session needs refreshing. Please sign out and sign in again, then try again.");

            using var retry = await _httpClient.DeleteAsync($"api/buyer/area-alerts/{alert.Id}");
            if (retry.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return (false, "Your buyer session has expired. Please sign out and sign in again, then try again.");
            return retry.IsSuccessStatusCode ? (true, null) : (false, await ReadApiErrorAsync(retry));
        }
        return response.IsSuccessStatusCode ? (true, null) : (false, await ReadApiErrorAsync(response));
    }

    public async Task<T?> GetAsync<T>(string apiPath)
    {
        await AddBearerTokenAsync();
        try
        {
            using var response = await _httpClient.GetAsync(apiPath);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && await RefreshApiTokenAsync())
            {
                using var retry = await _httpClient.GetAsync(apiPath);
                return retry.IsSuccessStatusCode ? await retry.Content.ReadFromJsonAsync<T>() : default;
            }
            return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<T>() : default;
        }
        catch (HttpRequestException) { return default; }
        catch (TaskCanceledException) { return default; }
    }

    public async Task<PropertyListViewModel> GetPropertiesAsync(PropertyListViewModel filter)
    {
        await AddBearerTokenAsync();
        var parameters = new List<string>();
        Add("search", filter.Search);
        Add("area", filter.Area);
        Add("propertyTypeId", filter.PropertyTypeId?.ToString());
        Add("listingType", filter.ListingType);
        Add("bedrooms", filter.Bedrooms?.ToString());
        Add("bathrooms", filter.Bathrooms?.ToString());
        Add("minSqft", filter.MinSqft?.ToString());
        Add("maxSqft", filter.MaxSqft?.ToString());
        Add("minPrice", filter.MinPrice?.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Add("maxPrice", filter.MaxPrice?.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Add("page", filter.Page.ToString());
        Add("pageSize", filter.PageSize.ToString());
        var path = "api/properties" + (parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty);
        var result = await _httpClient.GetFromJsonAsync<PropertyListViewModel>(path) ?? new PropertyListViewModel();
        result.Search = filter.Search;
        result.Area = filter.Area;
        result.PropertyTypeId = filter.PropertyTypeId;
        result.ListingType = filter.ListingType;
        result.Bedrooms = filter.Bedrooms;
        result.MinPrice = filter.MinPrice;
        result.MaxPrice = filter.MaxPrice;
        return result;

        void Add(string name, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value)) parameters.Add($"{name}={Uri.EscapeDataString(value)}");
        }
    }

    public async Task<PropertyDetailsViewModel?> GetPropertyAsync(int id)
    {
        await AddBearerTokenAsync();
        return await _httpClient.GetFromJsonAsync<PropertyDetailsViewModel>($"api/properties/{id}");
    }

    public async Task<(int? PropertyId, string? Error)> CreatePropertyAsync(SellerCreateListingViewModel model)
    {
        await AddBearerTokenAsync();
        var request = new
        {
            model.Title, model.Description, model.PropertyTypeId, model.LocationId, model.ListingType, model.ConditionStatus,
            model.Address, model.PostalCode, model.Latitude, model.Longitude, model.Bedrooms, model.Bathrooms, model.ParkingSpaces, model.SizeSqft, model.Price,
            model.PriceType, model.PaymentPlan, model.DownPayment, model.MonthlyRent, model.SecurityDeposit, model.FloorLevel,
            model.TotalFloors, model.HasBalcony, model.HasGarden, model.HasPool, model.HasSecurity, model.HasElevator,
            model.IsFurnished, model.HasParking, model.HasCctv
        };
        using var response = await _httpClient.PostAsJsonAsync("api/properties", request);
        if (!response.IsSuccessStatusCode) return (null, await ReadApiErrorAsync(response));
        var created = await response.Content.ReadFromJsonAsync<CreatedPropertyResponse>();
        return created is null ? (null, "The API did not return the new property ID.") : (created.Id, null);
    }

    public Task<(bool Success, string? Error)> UploadPropertyImageAsync(int propertyId, Microsoft.AspNetCore.Http.IFormFile file)
        => UploadPropertyFileAsync($"api/properties/{propertyId}/images", file);

    private async Task<(bool Success, string? Error)> UploadPropertyFileAsync(string path, Microsoft.AspNetCore.Http.IFormFile file)
    {
        await AddBearerTokenAsync();
        using var content = new MultipartFormDataContent();
        await using var stream = file.OpenReadStream();
        using var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType);
        content.Add(fileContent, "file", Path.GetFileName(file.FileName));
        using var response = await _httpClient.PostAsync(path, content);
        return response.IsSuccessStatusCode ? (true, null) : (false, await ReadApiErrorAsync(response));
    }

    private sealed record CreatedPropertyResponse(int Id, string Status);

    public async Task<(bool Success, string? Error)> UpdateVisitStatusAsync(int id, string status)
    {
        await AddBearerTokenAsync();
        using var response = await _httpClient.PatchAsJsonAsync($"api/seller/visits/{id}/status", new { status });
        return response.IsSuccessStatusCode ? (true, null) : (false, await ReadApiErrorAsync(response));
    }

    public async Task<(bool Success, string? Error)> UpdatePropertyAsync(int id, SellerEditListingViewModel model)
    {
        await AddBearerTokenAsync();
        var request = new
        {
            model.Title, model.Description, model.PropertyTypeId, model.LocationId, model.ListingType, model.ConditionStatus,
            model.Address, model.PostalCode, model.Latitude, model.Longitude, model.Bedrooms, model.Bathrooms, model.ParkingSpaces, model.SizeSqft, model.Price,
            model.PriceType, model.PaymentPlan, model.DownPayment, model.MonthlyRent, model.SecurityDeposit,
            model.FloorLevel, model.TotalFloors, model.HasBalcony, model.HasGarden, model.HasPool, model.HasSecurity,
            model.HasElevator, model.IsFurnished, model.HasParking, model.HasCctv
        };
        using var response = await _httpClient.PutAsJsonAsync($"api/properties/{id}", request);
        return response.IsSuccessStatusCode ? (true, null) : (false, await ReadApiErrorAsync(response));
    }

    public async Task<(bool Success, string? Error)> UpdateSellerProfileAsync(SellerProfileViewModel model)
    {
        await AddBearerTokenAsync();
        using var response = await _httpClient.PutAsJsonAsync("api/seller/profile", new { model.FullName, model.Phone, model.City, model.Bio });
        return response.IsSuccessStatusCode ? (true, null) : (false, await ReadApiErrorAsync(response));
    }

    public async Task<(bool Success, string? Error)> UploadSellerAssetAsync(int propertyId, string assetType, Microsoft.AspNetCore.Http.IFormFile file)
    {
        var path = string.Equals(assetType, "image", StringComparison.OrdinalIgnoreCase)
            ? $"api/properties/{propertyId}/images"
            : $"api/properties/{propertyId}/assets/{Uri.EscapeDataString(assetType)}";
        return await UploadPropertyFileAsync(path, file);
    }

    private static async Task<string> ReadApiErrorAsync(HttpResponseMessage response)
    {
        try
        {
            using var document = await System.Text.Json.JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            var root = document.RootElement;
            if (root.TryGetProperty("message", out var message) && message.ValueKind == System.Text.Json.JsonValueKind.String)
                return message.GetString()!;
            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                var details = errors.EnumerateObject().SelectMany(item => item.Value.ValueKind == System.Text.Json.JsonValueKind.Array
                    ? item.Value.EnumerateArray().Select(value => value.GetString()).Where(value => !string.IsNullOrWhiteSpace(value))
                    : Enumerable.Empty<string>()).ToArray();
                if (details.Length > 0) return string.Join(" ", details);
            }
            if (root.TryGetProperty("title", out var title) && title.ValueKind == System.Text.Json.JsonValueKind.String)
                return title.GetString()!;
        }
        catch (System.Text.Json.JsonException) { }
        return $"Request failed ({(int)response.StatusCode}).";
    }

    public async Task<(EventRegistrationResultViewModel? Registration, string? Error)> RegisterForEventAsync(int eventId, EventRegistrationInputViewModel model)
    {
        await AddBearerTokenAsync();
        var response = await _httpClient.PostAsJsonAsync($"api/events/{eventId}/registrations", model);
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<EventRegistrationResultViewModel>(), null);

        try
        {
            var error = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            if (error is not null && error.TryGetValue("message", out var message)) return (null, message);
        }
        catch (System.Text.Json.JsonException) { }
        return (null, "Registration could not be completed. Please check your details and try again.");
    }

    private async Task AddBearerTokenAsync()
    {
        var context = _httpContextAccessor.HttpContext;
        var principal = context?.User;
        if (context is null || principal?.Identity?.IsAuthenticated != true)
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
            return;
        }

        var expiry = principal.FindFirstValue("ApiTokenExpiresAt");
        if (DateTime.TryParse(expiry, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var expiresAt)
            && expiresAt <= DateTime.UtcNow.AddMinutes(1))
        {
            if (await RefreshApiTokenAsync()) return;
        }

        var token = principal.FindFirstValue("ApiToken");
        _httpClient.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(token)
            ? null
            : new AuthenticationHeaderValue("Bearer", token);
    }

    private async Task<bool> RefreshApiTokenAsync()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context is null || context.User.Identity?.IsAuthenticated != true) return false;

        await _refreshLock.WaitAsync();
        try
        {
            var principal = context.User;
            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            var refreshToken = principal.FindFirstValue("ApiRefreshToken");
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(refreshToken)) return false;

            using var refresh = await _httpClient.PostAsJsonAsync("api/auth/refresh", new { userId, refreshToken });
            if (!refresh.IsSuccessStatusCode) return false;

            var auth = await refresh.Content.ReadFromJsonAsync<AuthApiResponse>();
            if (auth is null || string.IsNullOrWhiteSpace(auth.Token) || string.IsNullOrWhiteSpace(auth.RefreshToken)) return false;

            var claims = principal.Claims.Where(c => c.Type is not ("ApiToken" or "ApiRefreshToken" or "ApiTokenExpiresAt")).ToList();
            claims.Add(new Claim("ApiToken", auth.Token));
            claims.Add(new Claim("ApiRefreshToken", auth.RefreshToken));
            claims.Add(new Claim("ApiTokenExpiresAt", auth.ExpiresAt.ToUniversalTime().ToString("O")));
            var refreshedPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, refreshedPrincipal);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
            return true;
        }
        finally { _refreshLock.Release(); }
    }

    private sealed class ApiErrorResponse { public List<string> Errors { get; set; } = []; }
}
