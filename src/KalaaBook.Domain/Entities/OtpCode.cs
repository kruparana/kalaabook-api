using KalaaBook.Domain.Common;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Domain.Entities;

public class OtpCode : BaseEntity
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; } = OtpPurpose.Login;
    public DateTime ExpiresAtUtc { get; set; }
    public int AttemptCount { get; set; }
    public bool IsUsed { get; set; }
    public string? RequestIp { get; set; }
}
