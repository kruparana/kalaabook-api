using KalaaBook.Application.Bookings.DTOs;
using KalaaBook.Application.Common.Models;

namespace KalaaBook.Application.Bookings.Interfaces;

public interface IRazorpayClient
{
    Task<string> CreateOrderAsync(int amountPaise, string receiptNumber, CancellationToken ct = default);
    bool VerifyPaymentSignature(string orderId, string paymentId, string signature);
    bool VerifyWebhookSignature(string payload, string signature);
    Task<string> CreateRefundAsync(string paymentId, int amountPaise, CancellationToken ct = default);
}

public interface IBookingService
{
    Task<CreateBookingResponse> CreateBookingAsync(Guid customerId, CreateBookingRequest request, CancellationToken ct = default);
    Task<BookingDetailDto> VerifyPaymentAsync(Guid customerId, VerifyBookingPaymentRequest request, CancellationToken ct = default);
    Task<PagedResponse<BookingSummaryDto>> GetMyCustomerBookingsAsync(Guid customerId, int page, int pageSize, CancellationToken ct = default);
    Task<PagedResponse<BookingSummaryDto>> GetMyArtistBookingsAsync(Guid artistUserId, int page, int pageSize, CancellationToken ct = default);
    Task<BookingDetailDto> GetBookingByIdAsync(Guid userId, Guid bookingId, CancellationToken ct = default);
    Task<BookingDetailDto> AcceptBookingAsync(Guid artistUserId, Guid bookingId, CancellationToken ct = default);
    Task<BookingDetailDto> DeclineBookingAsync(Guid artistUserId, Guid bookingId, DeclineBookingRequest request, CancellationToken ct = default);
    Task<BookingDetailDto> CancelByCustomerAsync(Guid customerId, Guid bookingId, CancelBookingRequest request, CancellationToken ct = default);
    Task<BookingDetailDto> CompleteBookingAsync(Guid artistUserId, Guid bookingId, CancellationToken ct = default);
    Task ProcessRazorpayWebhookAsync(string payload, string signature, CancellationToken ct = default);
    Task<int> ExpirePendingBookingsAsync(CancellationToken ct = default);
}
