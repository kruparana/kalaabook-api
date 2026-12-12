using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Catalog.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Public location endpoints (cities and areas).
/// </summary>
[ApiController]
[Route("api/v1/locations")]
public sealed class LocationsController(ICatalogService catalogService) : ControllerBase
{
    /// <summary>
    /// Returns all active cities and their active areas.
    /// </summary>
    /// <response code="200">List of active cities with areas.</response>
    [HttpGet("cities")]
    [ProducesResponseType(typeof(IReadOnlyList<CityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CityDto>>> GetCities(CancellationToken ct)
    {
        return Ok(await catalogService.GetCitiesAsync(ct));
    }
}
