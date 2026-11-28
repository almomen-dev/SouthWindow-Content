using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Web.Models;
using RealEstate.Web.Services;
using RealEstate.Web.ViewModels;

namespace RealEstate.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApiClient _apiClient;

    public HomeController(ApiClient apiClient) => _apiClient = apiClient;

    public async Task<IActionResult> Index()
    {
        try
        {
            var model = await _apiClient.GetHomeAsync();
            if (User.IsInRole("Buyer"))
            {
                var alerts = await _apiClient.GetAsync<List<BuyerAreaAlertViewModel>>("api/buyer/area-alerts") ?? [];
                model.FollowedLocationIds = alerts.Select(alert => alert.LocationId).ToHashSet();
            }
            return View(model);
        }
        catch (HttpRequestException)
        {
            // Keep the public page available when the API is temporarily offline.
            return View(new HomePageViewModel { ApiUnavailable = true });
        }
    }

    [HttpPost, Authorize(Roles = "Buyer"), ValidateAntiForgeryToken]
    public async Task<IActionResult> FollowArea(int locationId)
    {
        (bool Success, string? Error) result;
        try
        {
            result = await _apiClient.FollowAreaAsync(locationId);
        }
        catch (HttpRequestException)
        {
            result = (false, "Area alerts are temporarily unavailable. Please try again shortly.");
        }
        if (IsAjaxRequest()) return Json(new { success = result.Success, error = result.Error, following = result.Success });
        TempData[result.Success ? "AreaFollowSuccess" : "AreaFollowError"] = result.Success
            ? "You are now following this area. New listing alerts are enabled."
            : result.Error ?? "We could not follow this area. Please try again.";
        return Redirect(Url.Action(nameof(Index)) + "#areas");
    }

    [HttpPost, Authorize(Roles = "Buyer"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UnfollowArea(int locationId)
    {
        (bool Success, string? Error) result;
        try
        {
            result = await _apiClient.UnfollowAreaAsync(locationId);
        }
        catch (HttpRequestException)
        {
            result = (false, "Area alerts are temporarily unavailable. Please try again shortly.");
        }
        if (IsAjaxRequest()) return Json(new { success = result.Success, error = result.Error, following = false });
        TempData[result.Success ? "AreaFollowSuccess" : "AreaFollowError"] = result.Success
            ? "Area alert removed. You are no longer following this area."
            : result.Error ?? "We could not unfollow this area. Please try again.";
        return Redirect(Url.Action(nameof(Index)) + "#areas");
    }

    private bool IsAjaxRequest() => string.Equals(Request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

    public IActionResult About() => View();

    public IActionResult Contact() => View();

    public IActionResult Insights() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
