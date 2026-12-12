using System.Security.Claims;
using KalaaBook.Application.Auth.DTOs;
using KalaaBook.Application.Auth.Interfaces;
using KalaaBook.Application.Common.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Current authenticated user endpoints.
/// </summary>
[ApiController]
[Route("api/v1/me")]
[Authorize]
public sealed class MeController(IAuthService authService) : ControllerBase
{
    /// <summary>
    /// Returns the authenticated user's profile.
    /// </summary>
    /// <response code="200">User profile.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    [HttpGet]
    [ProducesResponseType(typeof(UserProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileResponse>> GetMe(CancellationToken ct)
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(rawId, out var userId))
            throw new UnauthorizedException("Invalid user token.");

        var profile = await authService.GetMeAsync(userId, ct);
        return Ok(profile);
    }
}
