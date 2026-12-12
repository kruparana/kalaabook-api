using KalaaBook.Application.Auth.DTOs;
using KalaaBook.Application.Auth.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Phone-OTP authentication and JWT token lifecycle endpoints.
/// </summary>
[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>
    /// Sends a 6-digit OTP to an Indian (+91) phone number.
    /// Rate limited to 3 requests per 10 minutes per phone and per IP.
    /// </summary>
    /// <response code="200">OTP sent successfully.</response>
    /// <response code="400">Invalid phone number format.</response>
    /// <response code="422">OTP send limit exceeded for phone or IP.</response>
    /// <response code="429">Rate limit exceeded.</response>
    [HttpPost("otp/send")]
    [EnableRateLimiting("auth-otp")]
    [ProducesResponseType(typeof(SendOtpResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<SendOtpResponse>> SendOtp(
        [FromBody] SendOtpRequest request,
        CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await authService.SendOtpAsync(request, ip, ct);
        return Ok(result);
    }

    /// <summary>
    /// Verifies a 6-digit OTP and returns JWT access + rotating refresh tokens.
    /// Creates the user on first login with the requested role (Customer or Artist).
    /// </summary>
    /// <response code="200">Authenticated successfully.</response>
    /// <response code="400">Validation error.</response>
    /// <response code="401">Invalid, expired, or max-attempts-exceeded OTP.</response>
    /// <response code="403">Account is blocked/inactive or Admin self-registration attempted.</response>
    [HttpPost("otp/verify")]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AuthTokenResponse>> VerifyOtp(
        [FromBody] VerifyOtpRequest request,
        CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await authService.VerifyOtpAsync(request, ip, ct);
        return Ok(result);
    }

    /// <summary>
    /// Exchanges a valid refresh token for a new access + refresh token pair.
    /// </summary>
    /// <response code="200">Tokens rotated successfully.</response>
    /// <response code="401">Invalid, expired, or revoked refresh token.</response>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthTokenResponse>> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await authService.RefreshTokenAsync(request, ip, ct);
        return Ok(result);
    }

    /// <summary>
    /// Revokes the provided refresh token.
    /// </summary>
    /// <response code="204">Logged out successfully.</response>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutRequest request,
        CancellationToken ct)
    {
        await authService.LogoutAsync(request, ct);
        return NoContent();
    }
}
