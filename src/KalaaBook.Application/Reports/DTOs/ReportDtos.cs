namespace KalaaBook.Application.Reports.DTOs;

public sealed record BookingSummaryReportDto(
    int TotalBookings,
    int RequestedCount,
    int AcceptedCount,
    int DeclinedCount,
    int ExpiredCount,
    int CancelledCount,
    int CompletedCount,
    long TotalBookingFeePaise,
    long TotalGstPaise,
    long TotalCollectedPaise);

public sealed record BookingExportRowDto(
    string BookingNumber,
    string ReceiptNumber,
    string Status,
    string ArtistBusinessName,
    string ServiceName,
    int ServicePricePaise,
    DateTime RequestedDate,
    TimeSpan RequestedTime,
    string ServiceLocationType,
    string CustomerName,
    string CustomerPhone,
    int BookingFeePaise,
    int GstPaise,
    int TotalPaidPaise,
    DateTime CreatedAtUtc);
