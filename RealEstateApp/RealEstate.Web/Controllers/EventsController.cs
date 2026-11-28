using Microsoft.AspNetCore.Mvc;
using RealEstate.Web.Services;
using RealEstate.Web.ViewModels;

namespace RealEstate.Web.Controllers;

public class EventsController : Controller
{
    private readonly ApiClient _api;
    public EventsController(ApiClient api) => _api = api;

    public async Task<IActionResult> Index()
    {
        var model = new EventPageViewModel();
        try { model.Events = await _api.GetAsync<List<EventListingViewModel>>("api/events") ?? []; }
        catch (HttpRequestException) { model.ApiUnavailable = true; }
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(int id, EventRegistrationInputViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["EventRegistrationError"] = "Enter a valid name, email, and phone number.";
            return RedirectToAction(nameof(Index));
        }
        try
        {
            var (registration, error) = await _api.RegisterForEventAsync(id, model);
            if (registration is null)
            {
                TempData["EventRegistrationError"] = error ?? "Registration failed.";
                return RedirectToAction(nameof(Index));
            }
            TempData["EventRegistrationCode"] = registration.RegistrationCode;
            TempData["EventRegistrationTitle"] = registration.EventTitle;
            TempData["EventRegistrationDate"] = registration.EventDate.ToString("O");
            TempData["EventRegistrationLocation"] = registration.EventLocation;
            TempData["EventRegistrationName"] = model.FullName;
            TempData["EventRegistrationInterests"] = model.AreasOfInterest;
            return RedirectToAction(nameof(Confirmation), new { code = registration.RegistrationCode, eventId = registration.EventId });
        }
        catch (HttpRequestException)
        {
            TempData["EventRegistrationError"] = "The registration service is temporarily unavailable.";
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Confirmation(string? code, int? eventId)
    {
        ViewBag.RegistrationCode = code ?? TempData["EventRegistrationCode"] as string;
        ViewBag.EventTitle = TempData["EventRegistrationTitle"] as string;
        ViewBag.EventDate = TempData["EventRegistrationDate"] as string;
        ViewBag.EventLocation = TempData["EventRegistrationLocation"] as string;
        ViewBag.RegistrantName = TempData["EventRegistrationName"] as string;
        ViewBag.EventInterests = TempData["EventRegistrationInterests"] as string;
        if (eventId.HasValue)
        {
            var item = await _api.GetAsync<EventListingViewModel>($"api/events/{eventId.Value}");
            if (item is not null)
            {
                ViewBag.EventTitle = item.Title;
                ViewBag.EventDate = item.EventDate.ToString("O");
                ViewBag.EventLocation = item.Location;
            }
        }
        return View();
    }
}
