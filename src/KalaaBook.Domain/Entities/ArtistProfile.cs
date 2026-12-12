using KalaaBook.Domain.Common;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Domain.Entities;

public class ArtistProfile : BaseEntity, ISoftDeletable
{
    public Guid UserId { get; set; }
    public Guid CityId { get; set; }
    public Guid AreaId { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public string? About { get; set; }
    public string Slug { get; set; } = string.Empty;
    public ArtistType ArtistType { get; set; } = ArtistType.Individual;
    public string? AddressLine { get; set; }
    public int StartingPricePaise { get; set; }
    public string? WhatsAppNumber { get; set; }
    public bool IsHomeServiceAvailable { get; set; }
    public bool IsSalonServiceAvailable { get; set; }
    public ProfileStatus ProfileStatus { get; set; } = ProfileStatus.Draft;
    public string? RejectionReason { get; set; }
    public DateTime? SubmittedAtUtc { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public bool IsVerified { get; set; }
    public Guid? CoverImageId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    public User User { get; set; } = null!;
    public City City { get; set; } = null!;
    public Area Area { get; set; } = null!;
    public ArtistPortfolioImage? CoverImage { get; set; }
    public ICollection<ArtistCategory> ArtistCategories { get; set; } = [];
    public ICollection<ArtistService> Services { get; set; } = [];
    public ICollection<ArtistPortfolioImage> PortfolioImages { get; set; } = [];
    public ICollection<Booking> Bookings { get; set; } = [];
}
