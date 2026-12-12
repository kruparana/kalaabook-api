using KalaaBook.Domain.Common;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Domain.Entities;

public class Refund : BaseEntity
{
    public Guid PaymentId { get; set; }
    public string? RazorpayRefundId { get; set; }
    public int AmountPaise { get; set; }
    public RefundStatus Status { get; set; } = RefundStatus.Pending;
    public RefundReason Reason { get; set; }
    public Guid? InitiatedByUserId { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }

    public Payment Payment { get; set; } = null!;
}
