using Microsoft.AspNetCore.Mvc;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Status = "Healthy",
            Application = "South Window Real Estate API",
            Timestamp = DateTime.UtcNow
        });
    }
}
