using KalaaBook.Domain.Common;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Domain.Entities;

public class User : BaseEntity
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public UserRole Role { get; set; } = UserRole.Customer;
    public string PreferredLanguage { get; set; } = "en";
    public bool IsActive { get; set; } = true;
    public bool IsBlocked { get; set; }
    public DateTime? LastLoginAtUtc { get; set; }

    public ArtistProfile? ArtistProfile { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<Booking> CustomerBookings { get; set; } = [];
}
