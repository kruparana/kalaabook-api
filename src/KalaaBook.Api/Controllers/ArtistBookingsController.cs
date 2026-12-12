using System.Security.Claims;
using KalaaBook.Application.Bookings.DTOs;
using KalaaBook.Application.Bookings.Interfaces;
using KalaaBook.Application.Common.Exceptions;
using KalaaBook.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Artist booking management endpoints (list, accept, decline, complete).
/// </summary>
[ApiController]
[Route("api/v1/artist/bookings")]
[Authorize(Roles = "Artist")]
public sealed class ArtistBookingsController(IBookingService bookingService) : ControllerBase
{
    /// <summary>
    /// Lists bookings received by the authenticated artist.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<BookingSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<BookingSummaryDto>>> GetMyBookings(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await bookingService.GetMyArtistBookingsAsync(GetUserId(), page, pageSize, ct));
    }

    /// <summary>
    /// Accepts a Requested booking.
    /// </summary>
    [HttpPost("{bookingId:guid}/accept")]
    [ProducesResponseType(typeof(BookingDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingDetailDto>> Accept(Guid bookingId, CancellationToken ct)
    {
        return Ok(await bookingService.AcceptBookingAsync(GetUserId(), bookingId, ct));
    }

    /// <summary>
    /// Declines a Requested booking and triggers an automatic booking-fee refund.
    /// </summary>
    [HttpPost("{bookingId:guid}/decline")]
    [ProducesResponseType(typeof(BookingDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingDetailDto>> Decline(
        Guid bookingId,
        [FromBody] DeclineBookingRequest request,
        CancellationToken ct)
    {
        return Ok(await bookingService.DeclineBookingAsync(GetUserId(), bookingId, request, ct));
    }

    /// <summary>
    /// Marks an Accepted booking as Completed.
    /// </summary>
    [HttpPost("{bookingId:guid}/complete")]
    [ProducesResponseType(typeof(BookingDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingDetailDto>> Complete(Guid bookingId, CancellationToken ct)
    {
        return Ok(await bookingService.CompleteBookingAsync(GetUserId(), bookingId, ct));
    }

    private Guid GetUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(rawId, out var userId)
            ? userId
            : throw new UnauthorizedException("Invalid user token.");
    }
}
