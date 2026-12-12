using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Catalog.Interfaces;
using KalaaBook.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Public artist discovery endpoints.
/// </summary>
[ApiController]
[Route("api/v1/artists")]
public sealed class ArtistsController(ICatalogService catalogService) : ControllerBase
{
    /// <summary>
    /// Searches approved artists with optional city, area, category, location type, and text filters.
    /// </summary>
    /// <response code="200">Paged list of approved artists.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<ArtistSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<ArtistSummaryDto>>> Search(
        [FromQuery] ArtistSearchQuery query,
        CancellationToken ct)
    {
        return Ok(await catalogService.SearchArtistsAsync(query, ct));
    }

    /// <summary>
    /// Returns an approved artist's public profile, services, and portfolio by slug.
    /// </summary>
    /// <response code="200">Artist detail.</response>
    /// <response code="404">Artist not found or not approved.</response>
    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(ArtistDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArtistDetailDto>> GetBySlug(string slug, CancellationToken ct)
    {
        return Ok(await catalogService.GetArtistBySlugAsync(slug, ct));
    }
}
