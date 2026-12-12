using KalaaBook.Application.Reports.DTOs;
using KalaaBook.Application.Reports.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Admin Dapper-powered booking reports and CSV exports.
/// </summary>
[ApiController]
[Route("api/v1/admin/reports")]
[Authorize(Roles = "Admin")]
public sealed class AdminReportsController(IReportService reportService) : ControllerBase
{
    /// <summary>
    /// Returns aggregated booking counts and booking-fee/GST totals.
    /// </summary>
    [HttpGet("bookings-summary")]
    [ProducesResponseType(typeof(BookingSummaryReportDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingSummaryReportDto>> GetBookingsSummary(
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        CancellationToken ct)
    {
        return Ok(await reportService.GetBookingsSummaryAsync(fromUtc, toUtc, ct));
    }

    /// <summary>
    /// Exports bookings as a UTF-8 CSV file.
    /// </summary>
    [HttpGet("bookings/export")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportBookings(
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        CancellationToken ct)
    {
        var csvBytes = await reportService.ExportBookingsCsvAsync(fromUtc, toUtc, ct);
        return File(csvBytes, "text/csv; charset=utf-8", $"kalaabook-bookings-{DateTime.UtcNow:yyyyMMdd}.csv");
    }
}
