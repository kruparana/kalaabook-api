using KalaaBook.Domain.Common;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Domain.Entities;

public class Booking : BaseEntity
{
    public string BookingNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public Guid ArtistProfileId { get; set; }
    public Guid ArtistServiceId { get; set; }
    public string ServiceNameSnapshot { get; set; } = string.Empty;
    public int ServicePricePaiseSnapshot { get; set; }
    public DateOnly RequestedDate { get; set; }
    public TimeOnly RequestedTime { get; set; }
    public ServiceLocationType ServiceLocationType { get; set; }
    public string? ServiceAddress { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string? CustomerNote { get; set; }
    public int BookingFeePaise { get; set; }
    public int GstPaise { get; set; }
    public int TotalPaidPaise { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public BookingStatus Status { get; set; } = BookingStatus.PaymentPending;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RespondedAtUtc { get; set; }
    public string? DeclineReason { get; set; }
    public CancelledBy? CancelledBy { get; set; }
    public string? CancellationReason { get; set; }
    public byte[] Version { get; set; } = [];

    public User Customer { get; set; } = null!;
    public ArtistProfile ArtistProfile { get; set; } = null!;
    public ArtistService ArtistService { get; set; } = null!;
    public ICollection<BookingStatusHistory> StatusHistory { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
}
