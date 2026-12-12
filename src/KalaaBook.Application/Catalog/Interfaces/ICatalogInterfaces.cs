using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Common.Models;

namespace KalaaBook.Application.Catalog.Interfaces;

public interface ICatalogService
{
    Task<IReadOnlyList<CityDto>> GetCitiesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ServiceCategoryDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<PagedResponse<ArtistSummaryDto>> SearchArtistsAsync(ArtistSearchQuery query, CancellationToken ct = default);
    Task<ArtistDetailDto> GetArtistBySlugAsync(string slug, CancellationToken ct = default);
}

public interface IArtistManagementService
{
    Task<ArtistDetailDto> GetMyProfileAsync(Guid userId, CancellationToken ct = default);
    Task<ArtistDetailDto> UpsertMyProfileAsync(Guid userId, UpsertArtistProfileRequest request, CancellationToken ct = default);
    Task SubmitForApprovalAsync(Guid userId, CancellationToken ct = default);
    Task<ArtistServiceDto> AddServiceAsync(Guid userId, UpsertArtistServiceRequest request, CancellationToken ct = default);
    Task<ArtistServiceDto> UpdateServiceAsync(Guid userId, Guid serviceId, UpsertArtistServiceRequest request, CancellationToken ct = default);
    Task DeleteServiceAsync(Guid userId, Guid serviceId, CancellationToken ct = default);
}
