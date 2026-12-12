using KalaaBook.Application.Reports.DTOs;

namespace KalaaBook.Application.Reports.Interfaces;

public interface IReportService
{
    Task<BookingSummaryReportDto> GetBookingsSummaryAsync(DateTime? fromUtc, DateTime? toUtc, CancellationToken ct = default);
    Task<byte[]> ExportBookingsCsvAsync(DateTime? fromUtc, DateTime? toUtc, CancellationToken ct = default);
}
