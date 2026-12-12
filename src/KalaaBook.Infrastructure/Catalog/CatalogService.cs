using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Catalog.Interfaces;
using KalaaBook.Application.Common.Exceptions;
using KalaaBook.Application.Common.Models;
using KalaaBook.Domain.Enums;
using KalaaBook.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KalaaBook.Infrastructure.Catalog;

public sealed class CatalogService(AppDbContext db) : ICatalogService
{
    public async Task<IReadOnlyList<CityDto>> GetCitiesAsync(CancellationToken ct = default)
    {
        return await db.Cities
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CityDto(
                c.Id,
                c.NameEn,
                c.NameGu,
                c.StateEn,
                c.StateGu,
                c.Slug,
                c.Areas
                    .Where(a => a.IsActive)
                    .OrderBy(a => a.DisplayOrder)
                    .Select(a => new AreaDto(a.Id, a.NameEn, a.NameGu, a.DisplayOrder))
                    .ToList()))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ServiceCategoryDto>> GetCategoriesAsync(CancellationToken ct = default)
    {
        return await db.ServiceCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new ServiceCategoryDto(c.Id, c.NameEn, c.NameGu, c.Slug, c.IconUrl, c.DisplayOrder))
            .ToListAsync(ct);
    }

    public async Task<PagedResponse<ArtistSummaryDto>> SearchArtistsAsync(
        ArtistSearchQuery query,
        CancellationToken ct = default)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 50);

        var q = db.ArtistProfiles
            .AsNoTracking()
            .Where(a => a.ProfileStatus == ProfileStatus.Approved);

        if (query.CityId.HasValue)
            q = q.Where(a => a.CityId == query.CityId.Value);

        if (query.AreaId.HasValue)
            q = q.Where(a => a.AreaId == query.AreaId.Value);

        if (query.CategoryId.HasValue)
            q = q.Where(a => a.ArtistCategories.Any(c => c.ServiceCategoryId == query.CategoryId.Value));

        if (query.LocationType == ServiceLocationType.Home)
            q = q.Where(a => a.IsHomeServiceAvailable);
        else if (query.LocationType == ServiceLocationType.Salon)
            q = q.Where(a => a.IsSalonServiceAvailable);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            q = q.Where(a => a.BusinessName.Contains(term) || (a.About != null && a.About.Contains(term)));
        }

        var totalCount = await q.CountAsync(ct);

        var items = await q
            .OrderByDescending(a => a.IsVerified)
            .ThenBy(a => a.BusinessName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new ArtistSummaryDto(
                a.Id,
                a.BusinessName,
                a.Slug,
                a.ArtistType.ToString(),
                a.City.NameEn,
                a.Area.NameEn,
                a.StartingPricePaise,
                a.IsHomeServiceAvailable,
                a.IsSalonServiceAvailable,
                a.IsVerified,
                a.CoverImage != null ? a.CoverImage.ThumbnailUrl : null,
                a.ArtistCategories.Select(c => c.ServiceCategory.NameEn).ToList()))
            .ToListAsync(ct);

        return new PagedResponse<ArtistSummaryDto>(items, page, pageSize, totalCount);
    }

    public async Task<ArtistDetailDto> GetArtistBySlugAsync(string slug, CancellationToken ct = default)
    {
        var artist = await db.ArtistProfiles
            .AsNoTracking()
            .Where(a => a.Slug == slug && a.ProfileStatus == ProfileStatus.Approved)
            .Select(a => new ArtistDetailDto(
                a.Id,
                a.BusinessName,
                a.About,
                a.Slug,
                a.ArtistType.ToString(),
                a.City.NameEn,
                a.Area.NameEn,
                a.AddressLine,
                a.StartingPricePaise,
                a.WhatsAppNumber,
                a.IsHomeServiceAvailable,
                a.IsSalonServiceAvailable,
                a.ProfileStatus.ToString(),
                a.IsVerified,
                a.ArtistCategories
                    .Select(c => new ServiceCategoryDto(
                        c.ServiceCategory.Id,
                        c.ServiceCategory.NameEn,
                        c.ServiceCategory.NameGu,
                        c.ServiceCategory.Slug,
                        c.ServiceCategory.IconUrl,
                        c.ServiceCategory.DisplayOrder))
                    .ToList(),
                a.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.PricePaise)
                    .Select(s => new ArtistServiceDto(
                        s.Id,
                        s.ServiceCategoryId,
                        s.ServiceCategory.NameEn,
                        s.Name,
                        s.Description,
                        s.PricePaise,
                        s.DurationMinutes,
                        s.IsActive))
                    .ToList(),
                a.PortfolioImages
                    .OrderBy(p => p.DisplayOrder)
                    .Select(p => new ArtistPortfolioImageDto(
                        p.Id,
                        p.ImageUrl,
                        p.ThumbnailUrl,
                        p.Caption,
                        p.Width,
                        p.Height,
                        p.DisplayOrder))
                    .ToList()))
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException($"Artist '{slug}' not found.");

        return artist;
    }
}
