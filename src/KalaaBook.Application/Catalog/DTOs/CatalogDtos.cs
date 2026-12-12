using KalaaBook.Domain.Enums;

namespace KalaaBook.Application.Catalog.DTOs;

public sealed record AreaDto(Guid Id, string NameEn, string NameGu, int DisplayOrder);

public sealed record CityDto(
    Guid Id,
    string NameEn,
    string NameGu,
    string StateEn,
    string StateGu,
    string Slug,
    IReadOnlyList<AreaDto> Areas);

public sealed record ServiceCategoryDto(
    Guid Id,
    string NameEn,
    string NameGu,
    string Slug,
    string? IconUrl,
    int DisplayOrder);

public sealed record ArtistServiceDto(
    Guid Id,
    Guid ServiceCategoryId,
    string CategoryNameEn,
    string Name,
    string? Description,
    int PricePaise,
    int DurationMinutes,
    bool IsActive);

public sealed record ArtistPortfolioImageDto(
    Guid Id,
    string ImageUrl,
    string ThumbnailUrl,
    string? Caption,
    int Width,
    int Height,
    int DisplayOrder);

public sealed record ArtistSummaryDto(
    Guid Id,
    string BusinessName,
    string Slug,
    string ArtistType,
    string CityNameEn,
    string AreaNameEn,
    int StartingPricePaise,
    bool IsHomeServiceAvailable,
    bool IsSalonServiceAvailable,
    bool IsVerified,
    string? CoverImageUrl,
    IReadOnlyList<string> CategoryNamesEn);

public sealed record ArtistDetailDto(
    Guid Id,
    string BusinessName,
    string? About,
    string Slug,
    string ArtistType,
    string CityNameEn,
    string AreaNameEn,
    string? AddressLine,
    int StartingPricePaise,
    string? WhatsAppNumber,
    bool IsHomeServiceAvailable,
    bool IsSalonServiceAvailable,
    string ProfileStatus,
    bool IsVerified,
    IReadOnlyList<ServiceCategoryDto> Categories,
    IReadOnlyList<ArtistServiceDto> Services,
    IReadOnlyList<ArtistPortfolioImageDto> PortfolioImages);

public sealed record ArtistSearchQuery(
    Guid? CityId,
    Guid? AreaId,
    Guid? CategoryId,
    ServiceLocationType? LocationType,
    string? Search,
    int Page = 1,
    int PageSize = 20);

public sealed record UpsertArtistProfileRequest(
    Guid CityId,
    Guid AreaId,
    string BusinessName,
    string? About,
    ArtistType ArtistType,
    string? AddressLine,
    string? WhatsAppNumber,
    bool IsHomeServiceAvailable,
    bool IsSalonServiceAvailable,
    IReadOnlyList<Guid> CategoryIds);

public sealed record UpsertArtistServiceRequest(
    Guid ServiceCategoryId,
    string Name,
    string? Description,
    int PricePaise,
    int DurationMinutes,
    bool IsActive = true);
