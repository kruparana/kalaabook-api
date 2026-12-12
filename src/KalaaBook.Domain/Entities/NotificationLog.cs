using KalaaBook.Domain.Common;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Domain.Entities;

public class NotificationLog : BaseEntity
{
    public Guid? UserId { get; set; }
    public NotificationChannel Channel { get; set; }
    public string TemplateKey { get; set; } = string.Empty;
    public string Recipient { get; set; } = string.Empty;
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
    public string? ProviderMessageId { get; set; }
    public string? Error { get; set; }
    public Guid? RelatedBookingId { get; set; }
}
