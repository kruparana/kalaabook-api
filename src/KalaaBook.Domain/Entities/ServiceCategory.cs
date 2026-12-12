using KalaaBook.Domain.Common;

namespace KalaaBook.Domain.Entities;

public class ServiceCategory : BaseEntity, ISoftDeletable
{
    public string NameEn { get; set; } = string.Empty;
    public string NameGu { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    public ICollection<ArtistCategory> ArtistCategories { get; set; } = [];
    public ICollection<ArtistService> ArtistServices { get; set; } = [];
}
