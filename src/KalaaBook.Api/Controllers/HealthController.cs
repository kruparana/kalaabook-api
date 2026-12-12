using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Service health and readiness endpoints.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public sealed class HealthController : ControllerBase
{
    /// <summary>
    /// Returns basic API liveness status.
    /// </summary>
    /// <response code="200">API is alive.</response>
    [HttpGet]
    [ProducesResponseType(typeof(HealthPingResponse), StatusCodes.Status200OK)]
    public ActionResult<HealthPingResponse> Get()
    {
        return Ok(new HealthPingResponse("ok", DateTime.UtcNow));
    }
}

/// <summary>
/// Basic health ping response.
/// </summary>
public sealed record HealthPingResponse(string Status, DateTime UtcTime);
