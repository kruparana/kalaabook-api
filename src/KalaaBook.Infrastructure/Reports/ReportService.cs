using System.Globalization;
using System.Text;
using Dapper;
using KalaaBook.Application.Reports.DTOs;
using KalaaBook.Application.Reports.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace KalaaBook.Infrastructure.Reports;

public sealed class ReportService(IConfiguration configuration) : IReportService
{
    private string ConnectionString => configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

    public async Task<BookingSummaryReportDto> GetBookingsSummaryAsync(
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT
                COUNT(*) AS TotalBookings,
                ISNULL(SUM(CASE WHEN Status = 'Requested' THEN 1 ELSE 0 END), 0) AS RequestedCount,
                ISNULL(SUM(CASE WHEN Status = 'Accepted' THEN 1 ELSE 0 END), 0) AS AcceptedCount,
                ISNULL(SUM(CASE WHEN Status = 'Declined' THEN 1 ELSE 0 END), 0) AS DeclinedCount,
                ISNULL(SUM(CASE WHEN Status = 'Expired' THEN 1 ELSE 0 END), 0) AS ExpiredCount,
                ISNULL(SUM(CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END), 0) AS CancelledCount,
                ISNULL(SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END), 0) AS CompletedCount,
                ISNULL(SUM(CASE WHEN Status <> 'PaymentPending' THEN CAST(BookingFeePaise AS BIGINT) ELSE 0 END), 0) AS TotalBookingFeePaise,
                ISNULL(SUM(CASE WHEN Status <> 'PaymentPending' THEN CAST(GstPaise AS BIGINT) ELSE 0 END), 0) AS TotalGstPaise,
                ISNULL(SUM(CASE WHEN Status <> 'PaymentPending' THEN CAST(TotalPaidPaise AS BIGINT) ELSE 0 END), 0) AS TotalCollectedPaise
            FROM Bookings
            WHERE (@FromUtc IS NULL OR CreatedAtUtc >= @FromUtc)
              AND (@ToUtc IS NULL OR CreatedAtUtc <= @ToUtc);
            """;

        await using var conn = new SqlConnection(ConnectionString);
        var cmd = new CommandDefinition(sql, new { FromUtc = fromUtc, ToUtc = toUtc }, cancellationToken: ct);
        return await conn.QuerySingleAsync<BookingSummaryReportDto>(cmd);
    }

    public async Task<byte[]> ExportBookingsCsvAsync(
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT
                b.BookingNumber,
                b.ReceiptNumber,
                b.Status,
                a.BusinessName AS ArtistBusinessName,
                b.ServiceNameSnapshot AS ServiceName,
                b.ServicePricePaiseSnapshot AS ServicePricePaise,
                CAST(b.RequestedDate AS DATETIME2) AS RequestedDate,
                CAST(b.RequestedTime AS TIME) AS RequestedTime,
                b.ServiceLocationType,
                b.CustomerName,
                b.CustomerPhone,
                b.BookingFeePaise,
                b.GstPaise,
                b.TotalPaidPaise,
                b.CreatedAtUtc
            FROM Bookings b
            INNER JOIN ArtistProfiles a ON a.Id = b.ArtistProfileId
            WHERE (@FromUtc IS NULL OR b.CreatedAtUtc >= @FromUtc)
              AND (@ToUtc IS NULL OR b.CreatedAtUtc <= @ToUtc)
            ORDER BY b.CreatedAtUtc DESC;
            """;

        await using var conn = new SqlConnection(ConnectionString);
        var cmd = new CommandDefinition(sql, new { FromUtc = fromUtc, ToUtc = toUtc }, cancellationToken: ct);
        var rows = await conn.QueryAsync<BookingExportRowDto>(cmd);

        var sb = new StringBuilder();
        sb.AppendLine("BookingNumber,ReceiptNumber,Status,ArtistBusinessName,ServiceName,ServicePricePaise,RequestedDate,RequestedTime,ServiceLocationType,CustomerName,CustomerPhone,BookingFeePaise,GstPaise,TotalPaidPaise,CreatedAtUtc");

        foreach (var r in rows)
        {
            sb.AppendLine(string.Join(",",
                Csv(r.BookingNumber),
                Csv(r.ReceiptNumber),
                Csv(r.Status),
                Csv(r.ArtistBusinessName),
                Csv(r.ServiceName),
                r.ServicePricePaise.ToString(CultureInfo.InvariantCulture),
                r.RequestedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                r.RequestedTime.ToString(@"hh\:mm", CultureInfo.InvariantCulture),
                Csv(r.ServiceLocationType),
                Csv(r.CustomerName),
                Csv(r.CustomerPhone),
                r.BookingFeePaise.ToString(CultureInfo.InvariantCulture),
                r.GstPaise.ToString(CultureInfo.InvariantCulture),
                r.TotalPaidPaise.ToString(CultureInfo.InvariantCulture),
                r.CreatedAtUtc.ToString("O", CultureInfo.InvariantCulture)));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string Csv(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return "\"\"";
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
