using KalaaBook.Domain.Common;

namespace KalaaBook.Domain.Entities;

public class PlatformSettings : BaseEntity
{
    public int BookingFeePaise { get; set; } = 9900;
    public int GstRateBps { get; set; } = 1800;
    public bool IsFeeInclusiveOfGst { get; set; } = true;
    public int RequestExpiryHours { get; set; } = 12;
    public int OtpExpiryMinutes { get; set; } = 5;
    public int MaxOtpAttempts { get; set; } = 5;
    public int MaxPortfolioImages { get; set; } = 20;
    public string SupportPhone { get; set; } = string.Empty;
    public string SupportEmail { get; set; } = string.Empty;
}
