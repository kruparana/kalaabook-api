using KalaaBook.Domain.Common;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid BookingId { get; set; }
    public string Provider { get; set; } = "Razorpay";
    public string RazorpayOrderId { get; set; } = string.Empty;
    public string? RazorpayPaymentId { get; set; }
    public int AmountPaise { get; set; }
    public string Currency { get; set; } = "INR";
    public string? Method { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Created;
    public bool SignatureVerified { get; set; }
    public string? FailureReason { get; set; }
    public DateTime? CapturedAtUtc { get; set; }

    public Booking Booking { get; set; } = null!;
    public ICollection<Refund> Refunds { get; set; } = [];
}
