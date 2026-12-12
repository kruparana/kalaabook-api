using KalaaBook.Application.Bookings.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Payment provider webhook endpoints.
/// </summary>
[ApiController]
[Route("api/v1/webhooks")]
public sealed class WebhooksController(IBookingService bookingService) : ControllerBase
{
    /// <summary>
    /// Receives and idempotently records Razorpay webhook events.
    /// </summary>
    [HttpPost("razorpay")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Razorpay(CancellationToken ct)
    {
        using var reader = new StreamReader(Request.Body);
        var payload = await reader.ReadToEndAsync(ct);
        var signature = Request.Headers["X-Razorpay-Signature"].FirstOrDefault() ?? string.Empty;

        await bookingService.ProcessRazorpayWebhookAsync(payload, signature, ct);
        return Ok();
    }
}
