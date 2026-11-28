using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.API.Controllers;

[ApiController, Route("api/lookups")]
public sealed class LookupsController(IAppDbContext db) : ControllerBase
{
    [HttpGet("property-types")]
    public async Task<IActionResult> PropertyTypes(CancellationToken ct) => Ok(await db.PropertyTypes.AsNoTracking()
        .OrderBy(t => t.DisplayOrder).Select(t => new { t.Id, t.Name, t.IconClass, t.DisplayOrder }).ToListAsync(ct));

    [HttpGet("locations")]
    public async Task<IActionResult> Locations([FromQuery] string? city, CancellationToken ct)
    {
        var query = db.Locations.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(city)) query = query.Where(l => l.City == city);
        return Ok(await query.OrderBy(l => l.AreaName).Select(l => new { l.Id, l.AreaName, l.City, l.Latitude, l.Longitude }).ToListAsync(ct));
    }
}
