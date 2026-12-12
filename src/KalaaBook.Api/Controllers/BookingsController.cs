using System.Security.Claims;
using KalaaBook.Application.Bookings.DTOs;
using KalaaBook.Application.Bookings.Interfaces;
using KalaaBook.Application.Common.Exceptions;
using KalaaBook.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Customer booking and Razorpay booking-fee payment endpoints.
/// </summary>
[ApiController]
[Route("api/v1/bookings")]
[Authorize]
public sealed class BookingsController(IBookingService bookingService) : ControllerBase
{
    /// <summary>
    /// Creates a booking in PaymentPending status and returns a Razorpay order for the booking fee.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(CreateBookingResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<CreateBookingResponse>> Create(
        [FromBody] CreateBookingRequest request,
        CancellationToken ct)
    {
        var created = await bookingService.CreateBookingAsync(GetUserId(), request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    /// <summary>
    /// Verifies Razorpay payment signature and moves the booking to Requested status.
    /// </summary>
    [HttpPost("verify-payment")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(BookingDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingDetailDto>> VerifyPayment(
        [FromBody] VerifyBookingPaymentRequest request,
        CancellationToken ct)
    {
        return Ok(await bookingService.VerifyPaymentAsync(GetUserId(), request, ct));
    }

    /// <summary>
    /// Lists the authenticated customer's bookings.
    /// </summary>
    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(PagedResponse<BookingSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<BookingSummaryDto>>> GetMyBookings(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await bookingService.GetMyCustomerBookingsAsync(GetUserId(), page, pageSize, ct));
    }

    /// <summary>
    /// Gets booking details by ID (accessible to the customer or the artist).
    /// </summary>
    [HttpGet("{bookingId:guid}")]
    [ProducesResponseType(typeof(BookingDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingDetailDto>> GetById(Guid bookingId, CancellationToken ct)
    {
        return Ok(await bookingService.GetBookingByIdAsync(GetUserId(), bookingId, ct));
    }

    /// <summary>
    /// Cancels a booking by the customer (auto-refunds if in Requested status).
    /// </summary>
    [HttpPost("{bookingId:guid}/cancel")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(BookingDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingDetailDto>> Cancel(
        Guid bookingId,
        [FromBody] CancelBookingRequest request,
        CancellationToken ct)
    {
        return Ok(await bookingService.CancelByCustomerAsync(GetUserId(), bookingId, request, ct));
    }

    private Guid GetUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(rawId, out var userId)
            ? userId
            : throw new UnauthorizedException("Invalid user token.");
    }
}
