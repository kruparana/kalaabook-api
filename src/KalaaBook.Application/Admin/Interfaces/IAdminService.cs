using KalaaBook.Application.Admin.DTOs;
using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Common.Models;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Application.Admin.Interfaces;

public interface IAdminService
{
    Task<PagedResponse<AdminArtistListItemDto>> GetArtistsAsync(ProfileStatus? status, int page, int pageSize, CancellationToken ct = default);
    Task ApproveArtistAsync(Guid adminUserId, Guid artistId, string? ip, CancellationToken ct = default);
    Task RejectArtistAsync(Guid adminUserId, Guid artistId, RejectArtistRequest request, string? ip, CancellationToken ct = default);
    Task SetArtistVerificationAsync(Guid adminUserId, Guid artistId, VerifyArtistRequest request, string? ip, CancellationToken ct = default);
    Task<CityDto> CreateCityAsync(CreateCityRequest request, CancellationToken ct = default);
    Task<AreaDto> CreateAreaAsync(CreateAreaRequest request, CancellationToken ct = default);
    Task<ServiceCategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default);
    Task<PlatformSettingsDto> GetSettingsAsync(CancellationToken ct = default);
    Task<PlatformSettingsDto> UpdateSettingsAsync(Guid adminUserId, UpdatePlatformSettingsRequest request, string? ip, CancellationToken ct = default);
}
