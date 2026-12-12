using KalaaBook.Domain.Common;

namespace KalaaBook.Domain.Entities;

public class City : BaseEntity, ISoftDeletable
{
    public string NameEn { get; set; } = string.Empty;
    public string NameGu { get; set; } = string.Empty;
    public string StateEn { get; set; } = string.Empty;
    public string StateGu { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    public ICollection<Area> Areas { get; set; } = [];
    public ICollection<ArtistProfile> ArtistProfiles { get; set; } = [];
}
