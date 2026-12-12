using KalaaBook.Domain.Enums;

namespace KalaaBook.Application.Bookings.DTOs;

public sealed record CreateBookingRequest(
    Guid ArtistProfileId,
    Guid ArtistServiceId,
    DateOnly RequestedDate,
    TimeOnly RequestedTime,
    ServiceLocationType ServiceLocationType,
    string? ServiceAddress,
    string CustomerName,
    string CustomerPhone,
    string? CustomerNote);

public sealed record CreateBookingResponse(
    Guid BookingId,
    string BookingNumber,
    string ReceiptNumber,
    int BookingFeePaise,
    int GstPaise,
    int TotalPaidPaise,
    string RazorpayOrderId,
    string Currency);

public sealed record VerifyBookingPaymentRequest(
    string RazorpayOrderId,
    string RazorpayPaymentId,
    string RazorpaySignature);

public sealed record DeclineBookingRequest(string Reason);

public sealed record CancelBookingRequest(string Reason);

public sealed record BookingSummaryDto(
    Guid Id,
    string BookingNumber,
    string ArtistBusinessName,
    string ServiceNameSnapshot,
    int ServicePricePaiseSnapshot,
    DateOnly RequestedDate,
    TimeOnly RequestedTime,
    string ServiceLocationType,
    int TotalPaidPaise,
    string Status,
    DateTime ExpiresAtUtc,
    DateTime CreatedAtUtc);

public sealed record BookingDetailDto(
    Guid Id,
    string BookingNumber,
    string ReceiptNumber,
    Guid CustomerId,
    Guid ArtistProfileId,
    string ArtistBusinessName,
    string ServiceNameSnapshot,
    int ServicePricePaiseSnapshot,
    DateOnly RequestedDate,
    TimeOnly RequestedTime,
    string ServiceLocationType,
    string? ServiceAddress,
    string CustomerName,
    string CustomerPhone,
    string? CustomerNote,
    int BookingFeePaise,
    int GstPaise,
    int TotalPaidPaise,
    string Status,
    DateTime ExpiresAtUtc,
    DateTime? RespondedAtUtc,
    string? DeclineReason,
    string? CancelledBy,
    string? CancellationReason,
    DateTime CreatedAtUtc);
