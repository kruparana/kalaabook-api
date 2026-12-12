using KalaaBook.Domain.Common;

namespace KalaaBook.Domain.Entities;

public class WebhookEvent : BaseEntity
{
    public string Provider { get; set; } = "Razorpay";
    public string EventId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public DateTime? ProcessedAtUtc { get; set; }
}
