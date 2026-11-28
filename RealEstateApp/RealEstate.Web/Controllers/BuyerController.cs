using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RealEstate.Web.Services;
using RealEstate.Web.ViewModels;

namespace RealEstate.Web.Controllers;

[Authorize(Roles = "Buyer")]
public class BuyerController : Controller
{
    private readonly ApiClient _api;
    public BuyerController(ApiClient api) => _api = api;

    public async Task<IActionResult> Dashboard()
    {
        var model = await _api.GetAsync<BuyerDashboardViewModel>("api/buyer/dashboard") ?? new BuyerDashboardViewModel();
        return View(model);
    }

    public IActionResult Requirements() => View();

    public IActionResult Watchlist() => View();

    public IActionResult Favorites() => View();

    public IActionResult AreaAlerts() => View();

    public IActionResult VisitBooking() => View();
}
