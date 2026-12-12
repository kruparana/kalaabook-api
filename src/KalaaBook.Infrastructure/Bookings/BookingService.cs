using System.Text.Json;
using KalaaBook.Application.Bookings.DTOs;
using KalaaBook.Application.Bookings.Interfaces;
using KalaaBook.Application.Common.Exceptions;
using KalaaBook.Application.Common.Models;
using KalaaBook.Domain.Entities;
using KalaaBook.Domain.Enums;
using KalaaBook.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KalaaBook.Infrastructure.Bookings;

public sealed class BookingService(AppDbContext db, IRazorpayClient razorpay) : IBookingService
{
    public async Task<CreateBookingResponse> CreateBookingAsync(
        Guid customerId,
        CreateBookingRequest request,
        CancellationToken ct = default)
    {
        var artist = await db.ArtistProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.ArtistProfileId && a.ProfileStatus == ProfileStatus.Approved, ct)
            ?? throw new NotFoundException("Artist not found or not approved.");

        if (request.ServiceLocationType == ServiceLocationType.Home && !artist.IsHomeServiceAvailable)
            throw new BusinessRuleException("This artist does not offer Home service.");
        if (request.ServiceLocationType == ServiceLocationType.Salon && !artist.IsSalonServiceAvailable)
            throw new BusinessRuleException("This artist does not offer Salon service.");

        var service = await db.ArtistServices
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.ArtistServiceId && s.ArtistProfileId == artist.Id && s.IsActive, ct)
            ?? throw new NotFoundException("Selected service not found or inactive.");

        var settings = await db.PlatformSettings.AsNoTracking().FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException("PlatformSettings not initialized.");

        var (feePaise, gstPaise, totalPaise) = CalculateFee(
            settings.BookingFeePaise, settings.GstRateBps, settings.IsFeeInclusiveOfGst);

        var bookingNumber = $"KB-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var receiptNumber = $"RCPT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var razorpayOrderId = await razorpay.CreateOrderAsync(totalPaise, receiptNumber, ct);

        var booking = new Booking
        {
            BookingNumber = bookingNumber,
            ReceiptNumber = receiptNumber,
            CustomerId = customerId,
            ArtistProfileId = artist.Id,
            ArtistServiceId = service.Id,
            ServiceNameSnapshot = service.Name,
            ServicePricePaiseSnapshot = service.PricePaise,
            RequestedDate = request.RequestedDate,
            RequestedTime = request.RequestedTime,
            ServiceLocationType = request.ServiceLocationType,
            ServiceAddress = request.ServiceAddress?.Trim(),
            CustomerName = request.CustomerName.Trim(),
            CustomerPhone = request.CustomerPhone.Trim(),
            CustomerNote = request.CustomerNote?.Trim(),
            BookingFeePaise = feePaise,
            GstPaise = gstPaise,
            TotalPaidPaise = totalPaise,
            Status = BookingStatus.PaymentPending,
            ExpiresAtUtc = DateTime.UtcNow.AddHours(settings.RequestExpiryHours)
        };

        db.Bookings.Add(booking);
        db.Payments.Add(new Payment
        {
            BookingId = booking.Id,
            Provider = "Razorpay",
            RazorpayOrderId = razorpayOrderId,
            AmountPaise = totalPaise,
            Currency = "INR",
            Status = PaymentStatus.Created
        });

        await db.SaveChangesAsync(ct);

        return new CreateBookingResponse(
            booking.Id,
            booking.BookingNumber,
            booking.ReceiptNumber,
            feePaise,
            gstPaise,
            totalPaise,
            razorpayOrderId,
            "INR");
    }

    public async Task<BookingDetailDto> VerifyPaymentAsync(
        Guid customerId,
        VerifyBookingPaymentRequest request,
        CancellationToken ct = default)
    {
        var payment = await db.Payments
            .Include(p => p.Booking)
            .ThenInclude(b => b.ArtistProfile)
            .FirstOrDefaultAsync(p => p.RazorpayOrderId == request.RazorpayOrderId, ct)
            ?? throw new NotFoundException("Payment order not found.");

        if (payment.Booking.CustomerId != customerId)
            throw new ForbiddenException("You do not own this booking.");

        if (payment.Status == PaymentStatus.Captured)
            return MapDetail(payment.Booking);

        if (!razorpay.VerifyPaymentSignature(request.RazorpayOrderId, request.RazorpayPaymentId, request.RazorpaySignature))
            throw new UnauthorizedException("Invalid Razorpay payment signature.");

        payment.RazorpayPaymentId = request.RazorpayPaymentId;
        payment.SignatureVerified = true;
        payment.Status = PaymentStatus.Captured;
        payment.CapturedAtUtc = DateTime.UtcNow;

        var fromStatus = payment.Booking.Status;
        payment.Booking.Status = BookingStatus.Requested;

        db.BookingStatusHistories.Add(new BookingStatusHistory
        {
            BookingId = payment.Booking.Id,
            FromStatus = fromStatus,
            ToStatus = BookingStatus.Requested,
            ChangedByUserId = customerId,
            Note = "Booking fee captured via Razorpay."
        });

        await db.SaveChangesAsync(ct);
        return MapDetail(payment.Booking);
    }

    public async Task<PagedResponse<BookingSummaryDto>> GetMyCustomerBookingsAsync(
        Guid customerId,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var q = db.Bookings.AsNoTracking().Where(b => b.CustomerId == customerId);
        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(b => b.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookingSummaryDto(
                b.Id,
                b.BookingNumber,
                b.ArtistProfile.BusinessName,
                b.ServiceNameSnapshot,
                b.ServicePricePaiseSnapshot,
                b.RequestedDate,
                b.RequestedTime,
                b.ServiceLocationType.ToString(),
                b.TotalPaidPaise,
                b.Status.ToString(),
                b.ExpiresAtUtc,
                b.CreatedAtUtc))
            .ToListAsync(ct);

        return new PagedResponse<BookingSummaryDto>(items, page, pageSize, total);
    }

    public async Task<PagedResponse<BookingSummaryDto>> GetMyArtistBookingsAsync(
        Guid artistUserId,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var artistId = await db.ArtistProfiles
            .Where(a => a.UserId == artistUserId)
            .Select(a => (Guid?)a.Id)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Artist profile not found.");

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var q = db.Bookings.AsNoTracking().Where(b => b.ArtistProfileId == artistId);
        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(b => b.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookingSummaryDto(
                b.Id,
                b.BookingNumber,
                b.ArtistProfile.BusinessName,
                b.ServiceNameSnapshot,
                b.ServicePricePaiseSnapshot,
                b.RequestedDate,
                b.RequestedTime,
                b.ServiceLocationType.ToString(),
                b.TotalPaidPaise,
                b.Status.ToString(),
                b.ExpiresAtUtc,
                b.CreatedAtUtc))
            .ToListAsync(ct);

        return new PagedResponse<BookingSummaryDto>(items, page, pageSize, total);
    }

    public async Task<BookingDetailDto> GetBookingByIdAsync(Guid userId, Guid bookingId, CancellationToken ct = default)
    {
        var booking = await db.Bookings
            .AsNoTracking()
            .Include(b => b.ArtistProfile)
            .FirstOrDefaultAsync(b => b.Id == bookingId, ct)
            ?? throw new NotFoundException("Booking not found.");

        if (booking.CustomerId != userId && booking.ArtistProfile.UserId != userId)
            throw new ForbiddenException("You do not have access to this booking.");

        return MapDetail(booking);
    }

    public async Task<BookingDetailDto> AcceptBookingAsync(Guid artistUserId, Guid bookingId, CancellationToken ct = default)
    {
        var booking = await LoadArtistBookingAsync(artistUserId, bookingId, ct);
        if (booking.Status != BookingStatus.Requested)
            throw new BusinessRuleException($"Cannot accept booking in status '{booking.Status}'.");

        if (booking.ExpiresAtUtc < DateTime.UtcNow)
            throw new BusinessRuleException("Booking request has already expired.");

        booking.Status = BookingStatus.Accepted;
        booking.RespondedAtUtc = DateTime.UtcNow;

        db.BookingStatusHistories.Add(new BookingStatusHistory
        {
            BookingId = booking.Id,
            FromStatus = BookingStatus.Requested,
            ToStatus = BookingStatus.Accepted,
            ChangedByUserId = artistUserId,
            Note = "Accepted by artist."
        });

        await db.SaveChangesAsync(ct);
        return MapDetail(booking);
    }

    public async Task<BookingDetailDto> DeclineBookingAsync(
        Guid artistUserId,
        Guid bookingId,
        DeclineBookingRequest request,
        CancellationToken ct = default)
    {
        var booking = await LoadArtistBookingAsync(artistUserId, bookingId, ct);
        if (booking.Status != BookingStatus.Requested)
            throw new BusinessRuleException($"Cannot decline booking in status '{booking.Status}'.");

        booking.Status = BookingStatus.Declined;
        booking.RespondedAtUtc = DateTime.UtcNow;
        booking.DeclineReason = request.Reason.Trim();

        db.BookingStatusHistories.Add(new BookingStatusHistory
        {
            BookingId = booking.Id,
            FromStatus = BookingStatus.Requested,
            ToStatus = BookingStatus.Declined,
            ChangedByUserId = artistUserId,
            Note = booking.DeclineReason
        });

        await TriggerRefundAsync(booking, RefundReason.ArtistDeclined, artistUserId, ct);
        await db.SaveChangesAsync(ct);
        return MapDetail(booking);
    }

    public async Task<BookingDetailDto> CancelByCustomerAsync(
        Guid customerId,
        Guid bookingId,
        CancelBookingRequest request,
        CancellationToken ct = default)
    {
        var booking = await db.Bookings
            .Include(b => b.ArtistProfile)
            .Include(b => b.Payments)
            .FirstOrDefaultAsync(b => b.Id == bookingId, ct)
            ?? throw new NotFoundException("Booking not found.");

        if (booking.CustomerId != customerId)
            throw new ForbiddenException("You do not own this booking.");

        if (booking.Status is not (BookingStatus.PaymentPending or BookingStatus.Requested or BookingStatus.Accepted))
            throw new BusinessRuleException($"Cannot cancel booking in status '{booking.Status}'.");

        var fromStatus = booking.Status;
        booking.Status = BookingStatus.Cancelled;
        booking.CancelledBy = CancelledBy.Customer;
        booking.CancellationReason = request.Reason.Trim();

        db.BookingStatusHistories.Add(new BookingStatusHistory
        {
            BookingId = booking.Id,
            FromStatus = fromStatus,
            ToStatus = BookingStatus.Cancelled,
            ChangedByUserId = customerId,
            Note = booking.CancellationReason
        });

        if (fromStatus == BookingStatus.Requested)
            await TriggerRefundAsync(booking, RefundReason.CustomerCancelled, customerId, ct);

        await db.SaveChangesAsync(ct);
        return MapDetail(booking);
    }

    public async Task<BookingDetailDto> CompleteBookingAsync(Guid artistUserId, Guid bookingId, CancellationToken ct = default)
    {
        var booking = await LoadArtistBookingAsync(artistUserId, bookingId, ct);
        if (booking.Status != BookingStatus.Accepted)
            throw new BusinessRuleException($"Cannot complete booking in status '{booking.Status}'.");

        booking.Status = BookingStatus.Completed;
        db.BookingStatusHistories.Add(new BookingStatusHistory
        {
            BookingId = booking.Id,
            FromStatus = BookingStatus.Accepted,
            ToStatus = BookingStatus.Completed,
            ChangedByUserId = artistUserId,
            Note = "Marked completed by artist."
        });

        await db.SaveChangesAsync(ct);
        return MapDetail(booking);
    }

    public async Task ProcessRazorpayWebhookAsync(string payload, string signature, CancellationToken ct = default)
    {
        if (!razorpay.VerifyWebhookSignature(payload, signature))
            throw new UnauthorizedException("Invalid Razorpay webhook signature.");

        using var doc = JsonDocument.Parse(payload);
        var eventType = doc.RootElement.TryGetProperty("event", out var ev) ? ev.GetString() ?? "unknown" : "unknown";
        var eventId = doc.RootElement.TryGetProperty("id", out var idEl)
            ? idEl.GetString() ?? Guid.NewGuid().ToString("N")
            : Guid.NewGuid().ToString("N");

        if (await db.WebhookEvents.AnyAsync(w => w.EventId == eventId, ct))
            return;

        db.WebhookEvents.Add(new WebhookEvent
        {
            Provider = "Razorpay",
            EventId = eventId,
            EventType = eventType,
            PayloadJson = payload,
            ProcessedAtUtc = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);
    }

    public async Task<int> ExpirePendingBookingsAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var expired = await db.Bookings
            .Include(b => b.Payments)
            .Where(b => b.Status == BookingStatus.Requested && b.ExpiresAtUtc <= now)
            .ToListAsync(ct);

        foreach (var booking in expired)
        {
            booking.Status = BookingStatus.Expired;
            db.BookingStatusHistories.Add(new BookingStatusHistory
            {
                BookingId = booking.Id,
                FromStatus = BookingStatus.Requested,
                ToStatus = BookingStatus.Expired,
                ChangedByUserId = null,
                Note = "Auto-expired after request window."
            });
            await TriggerRefundAsync(booking, RefundReason.Expired, null, ct);
        }

        if (expired.Count > 0)
            await db.SaveChangesAsync(ct);

        return expired.Count;
    }

    private async Task<Booking> LoadArtistBookingAsync(Guid artistUserId, Guid bookingId, CancellationToken ct)
    {
        var booking = await db.Bookings
            .Include(b => b.ArtistProfile)
            .Include(b => b.Payments)
            .FirstOrDefaultAsync(b => b.Id == bookingId, ct)
            ?? throw new NotFoundException("Booking not found.");

        if (booking.ArtistProfile.UserId != artistUserId)
            throw new ForbiddenException("You do not own this booking.");

        return booking;
    }

    private async Task TriggerRefundAsync(Booking booking, RefundReason reason, Guid? initiatedBy, CancellationToken ct)
    {
        var capturedPayment = booking.Payments.FirstOrDefault(p => p.Status == PaymentStatus.Captured);
        if (capturedPayment is null || string.IsNullOrWhiteSpace(capturedPayment.RazorpayPaymentId))
            return;

        var refundId = await razorpay.CreateRefundAsync(capturedPayment.RazorpayPaymentId, capturedPayment.AmountPaise, ct);
        capturedPayment.Status = PaymentStatus.Refunded;

        db.Refunds.Add(new Refund
        {
            PaymentId = capturedPayment.Id,
            RazorpayRefundId = refundId,
            AmountPaise = capturedPayment.AmountPaise,
            Status = RefundStatus.Processed,
            Reason = reason,
            InitiatedByUserId = initiatedBy,
            ProcessedAtUtc = DateTime.UtcNow
        });
    }

    private static (int FeePaise, int GstPaise, int TotalPaise) CalculateFee(
        int configuredFeePaise,
        int gstRateBps,
        bool isInclusive)
    {
        if (gstRateBps <= 0)
            return (configuredFeePaise, 0, configuredFeePaise);

        if (isInclusive)
        {
            var baseFee = (int)Math.Round(configuredFeePaise * 10000m / (10000m + gstRateBps), MidpointRounding.AwayFromZero);
            var gst = configuredFeePaise - baseFee;
            return (baseFee, gst, configuredFeePaise);
        }

        var extraGst = (int)Math.Round(configuredFeePaise * gstRateBps / 10000m, MidpointRounding.AwayFromZero);
        return (configuredFeePaise, extraGst, configuredFeePaise + extraGst);
    }

    private static BookingDetailDto MapDetail(Booking b) => new(
        b.Id,
        b.BookingNumber,
        b.ReceiptNumber,
        b.CustomerId,
        b.ArtistProfileId,
        b.ArtistProfile.BusinessName,
        b.ServiceNameSnapshot,
        b.ServicePricePaiseSnapshot,
        b.RequestedDate,
        b.RequestedTime,
        b.ServiceLocationType.ToString(),
        b.ServiceAddress,
        b.CustomerName,
        b.CustomerPhone,
        b.CustomerNote,
        b.BookingFeePaise,
        b.GstPaise,
        b.TotalPaidPaise,
        b.Status.ToString(),
        b.ExpiresAtUtc,
        b.RespondedAtUtc,
        b.DeclineReason,
        b.CancelledBy?.ToString(),
        b.CancellationReason,
        b.CreatedAtUtc);
}
