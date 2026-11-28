using Microsoft.AspNetCore.Mvc;

namespace RealEstate.Web.Controllers;

public class TestimonialsController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Submit() => View();
}
