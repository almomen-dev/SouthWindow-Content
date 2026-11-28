using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RealEstate.Web.Services;
using RealEstate.Web.ViewModels;

namespace RealEstate.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApiClient _api;
    public AdminController(ApiClient api) => _api = api;

    public async Task<IActionResult> Dashboard()
    {
        var model = await _api.GetAsync<AdminDashboardViewModel>("api/admin/dashboard") ?? new AdminDashboardViewModel();
        model.Properties = await _api.GetAsync<List<AdminPropertyStatusViewModel>>("api/admin/properties") ?? [];
        return View(model);
    }

    public IActionResult Analytics() => View();

    public IActionResult ListingApprovals() => View();

    public IActionResult TestimonialModeration() => View();

    public IActionResult DeveloperProgress() => View("~/Views/Seller/DeveloperProgress.cshtml");

    public IActionResult Users() => View();
}
