using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Catalog.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Public service category endpoints.
/// </summary>
[ApiController]
[Route("api/v1/categories")]
public sealed class CategoriesController(ICatalogService catalogService) : ControllerBase
{
    /// <summary>
    /// Returns all active service categories (Nail, Mehendi, Makeup, Hair &amp; Salon, Bridal).
    /// </summary>
    /// <response code="200">List of active categories.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ServiceCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServiceCategoryDto>>> GetCategories(CancellationToken ct)
    {
        return Ok(await catalogService.GetCategoriesAsync(ct));
    }
}
