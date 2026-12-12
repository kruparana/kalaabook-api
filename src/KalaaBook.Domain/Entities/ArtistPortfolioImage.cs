using KalaaBook.Domain.Common;

namespace KalaaBook.Domain.Entities;

public class ArtistPortfolioImage : BaseEntity, ISoftDeletable
{
    public Guid ArtistProfileId { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    public ArtistProfile ArtistProfile { get; set; } = null!;
}
