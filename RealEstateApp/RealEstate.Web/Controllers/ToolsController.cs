using Microsoft.AspNetCore.Mvc;

namespace RealEstate.Web.Controllers;

public class ToolsController : Controller
{
    public IActionResult LoanCalculator() => View();

    public IActionResult LoanEligibility() => View();

    public IActionResult LoanSupport() => View();

    public IActionResult FarCalculator() => View();

    public IActionResult PaintCostCalculator() => View();

    public IActionResult RegistrationCostCalculator() => View();

    public IActionResult LegalDocumentsInfo() => View();
}
