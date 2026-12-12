using System.Security.Claims;
using KalaaBook.Application.Admin.DTOs;
using KalaaBook.Application.Admin.Interfaces;
using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Common.Exceptions;
using KalaaBook.Application.Common.Models;
using KalaaBook.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Admin moderation, master data, and platform settings endpoints.
/// </summary>
[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminController(IAdminService adminService) : ControllerBase
{
    /// <summary>
    /// Lists artist profiles with optional status filter.
    /// </summary>
    [HttpGet("artists")]
    [ProducesResponseType(typeof(PagedResponse<AdminArtistListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<AdminArtistListItemDto>>> GetArtists(
        [FromQuery] ProfileStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await adminService.GetArtistsAsync(status, page, pageSize, ct));
    }

    /// <summary>
    /// Approves an artist profile so it becomes visible in public search.
    /// </summary>
    [HttpPost("artists/{artistId:guid}/approve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ApproveArtist(Guid artistId, CancellationToken ct)
    {
        await adminService.ApproveArtistAsync(GetUserId(), artistId, GetIp(), ct);
        return NoContent();
    }

    /// <summary>
    /// Rejects an artist profile with a reason.
    /// </summary>
    [HttpPost("artists/{artistId:guid}/reject")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RejectArtist(
        Guid artistId,
        [FromBody] RejectArtistRequest request,
        CancellationToken ct)
    {
        await adminService.RejectArtistAsync(GetUserId(), artistId, request, GetIp(), ct);
        return NoContent();
    }

    /// <summary>
    /// Grants or revokes the verified badge for an artist profile.
    /// </summary>
    [HttpPatch("artists/{artistId:guid}/verify")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VerifyArtist(
        Guid artistId,
        [FromBody] VerifyArtistRequest request,
        CancellationToken ct)
    {
        await adminService.SetArtistVerificationAsync(GetUserId(), artistId, request, GetIp(), ct);
        return NoContent();
    }

    /// <summary>
    /// Creates a new city.
    /// </summary>
    [HttpPost("cities")]
    [ProducesResponseType(typeof(CityDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CityDto>> CreateCity([FromBody] CreateCityRequest request, CancellationToken ct)
    {
        var created = await adminService.CreateCityAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    /// <summary>
    /// Creates a new area under a city.
    /// </summary>
    [HttpPost("areas")]
    [ProducesResponseType(typeof(AreaDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<AreaDto>> CreateArea([FromBody] CreateAreaRequest request, CancellationToken ct)
    {
        var created = await adminService.CreateAreaAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    /// <summary>
    /// Creates a new service category.
    /// </summary>
    [HttpPost("categories")]
    [ProducesResponseType(typeof(ServiceCategoryDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ServiceCategoryDto>> CreateCategory(
        [FromBody] CreateCategoryRequest request,
        CancellationToken ct)
    {
        var created = await adminService.CreateCategoryAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    /// <summary>
    /// Returns the singleton platform settings.
    /// </summary>
    [HttpGet("settings")]
    [ProducesResponseType(typeof(PlatformSettingsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PlatformSettingsDto>> GetSettings(CancellationToken ct)
    {
        return Ok(await adminService.GetSettingsAsync(ct));
    }

    /// <summary>
    /// Updates the singleton platform settings.
    /// </summary>
    [HttpPut("settings")]
    [ProducesResponseType(typeof(PlatformSettingsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PlatformSettingsDto>> UpdateSettings(
        [FromBody] UpdatePlatformSettingsRequest request,
        CancellationToken ct)
    {
        return Ok(await adminService.UpdateSettingsAsync(GetUserId(), request, GetIp(), ct));
    }

    private Guid GetUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(rawId, out var userId)
            ? userId
            : throw new UnauthorizedException("Invalid user token.");
    }

    private string? GetIp() => HttpContext.Connection.RemoteIpAddress?.ToString();
}
