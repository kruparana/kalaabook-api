using KalaaBook.Domain.Common;

namespace KalaaBook.Domain.Entities;

public class ArtistService : BaseEntity, ISoftDeletable
{
    public Guid ArtistProfileId { get; set; }
    public Guid ServiceCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PricePaise { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    public ArtistProfile ArtistProfile { get; set; } = null!;
    public ServiceCategory ServiceCategory { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = [];
}
