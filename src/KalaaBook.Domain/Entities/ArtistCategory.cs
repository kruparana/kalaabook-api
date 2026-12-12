namespace KalaaBook.Domain.Entities;

public class ArtistCategory
{
    public Guid ArtistProfileId { get; set; }
    public Guid ServiceCategoryId { get; set; }

    public ArtistProfile ArtistProfile { get; set; } = null!;
    public ServiceCategory ServiceCategory { get; set; } = null!;
}
