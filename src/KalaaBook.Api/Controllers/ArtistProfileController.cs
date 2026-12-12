using System.Security.Claims;
using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Catalog.Interfaces;
using KalaaBook.Application.Common.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Artist self-management endpoints for profile and services.
/// </summary>
[ApiController]
[Route("api/v1/artist")]
[Authorize(Roles = "Artist")]
public sealed class ArtistProfileController(IArtistManagementService artistService) : ControllerBase
{
    /// <summary>
    /// Returns the authenticated artist's own profile (any status).
    /// </summary>
    /// <response code="200">Artist profile.</response>
    /// <response code="404">Profile not created yet.</response>
    [HttpGet("profile")]
    [ProducesResponseType(typeof(ArtistDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArtistDetailDto>> GetMyProfile(CancellationToken ct)
    {
        return Ok(await artistService.GetMyProfileAsync(GetUserId(), ct));
    }

    /// <summary>
    /// Creates or updates the authenticated artist's profile and categories.
    /// </summary>
    /// <response code="200">Updated artist profile.</response>
    /// <response code="400">Validation error.</response>
    /// <response code="422">Invalid city/area or category selection.</response>
    [HttpPut("profile")]
    [ProducesResponseType(typeof(ArtistDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ArtistDetailDto>> UpsertMyProfile(
        [FromBody] UpsertArtistProfileRequest request,
        CancellationToken ct)
    {
        return Ok(await artistService.UpsertMyProfileAsync(GetUserId(), request, ct));
    }

    /// <summary>
    /// Submits a Draft or Rejected artist profile for Admin approval.
    /// </summary>
    /// <response code="204">Submitted for approval.</response>
    /// <response code="422">Profile has no active services or is not in Draft/Rejected status.</response>
    [HttpPost("profile/submit")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitForApproval(CancellationToken ct)
    {
        await artistService.SubmitForApprovalAsync(GetUserId(), ct);
        return NoContent();
    }

    /// <summary>
    /// Adds a new service to the authenticated artist's profile.
    /// </summary>
    /// <response code="201">Service created.</response>
    [HttpPost("services")]
    [ProducesResponseType(typeof(ArtistServiceDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ArtistServiceDto>> AddService(
        [FromBody] UpsertArtistServiceRequest request,
        CancellationToken ct)
    {
        var created = await artistService.AddServiceAsync(GetUserId(), request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    /// <summary>
    /// Updates an existing service belonging to the authenticated artist.
    /// </summary>
    /// <response code="200">Service updated.</response>
    /// <response code="404">Service not found.</response>
    [HttpPut("services/{serviceId:guid}")]
    [ProducesResponseType(typeof(ArtistServiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArtistServiceDto>> UpdateService(
        Guid serviceId,
        [FromBody] UpsertArtistServiceRequest request,
        CancellationToken ct)
    {
        return Ok(await artistService.UpdateServiceAsync(GetUserId(), serviceId, request, ct));
    }

    /// <summary>
    /// Soft-deletes a service belonging to the authenticated artist.
    /// </summary>
    /// <response code="204">Service deleted.</response>
    /// <response code="404">Service not found.</response>
    [HttpDelete("services/{serviceId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteService(Guid serviceId, CancellationToken ct)
    {
        await artistService.DeleteServiceAsync(GetUserId(), serviceId, ct);
        return NoContent();
    }

    private Guid GetUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(rawId, out var userId)
            ? userId
            : throw new UnauthorizedException("Invalid user token.");
    }
}
