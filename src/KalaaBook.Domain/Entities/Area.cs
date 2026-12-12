using KalaaBook.Domain.Common;

namespace KalaaBook.Domain.Entities;

public class Area : BaseEntity, ISoftDeletable
{
    public Guid CityId { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameGu { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    public City City { get; set; } = null!;
    public ICollection<ArtistProfile> ArtistProfiles { get; set; } = [];
}
