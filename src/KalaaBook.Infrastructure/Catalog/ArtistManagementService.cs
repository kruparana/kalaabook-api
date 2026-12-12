using System.Text.RegularExpressions;
using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Catalog.Interfaces;
using KalaaBook.Application.Common.Exceptions;
using KalaaBook.Domain.Entities;
using KalaaBook.Domain.Enums;
using KalaaBook.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KalaaBook.Infrastructure.Catalog;

public sealed partial class ArtistManagementService(AppDbContext db) : IArtistManagementService
{
    public async Task<ArtistDetailDto> GetMyProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var profile = await db.ArtistProfiles
            .AsNoTracking()
            .Where(a => a.UserId == userId)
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
            ?? throw new NotFoundException("Artist profile not created yet.");

        return profile;
    }

    public async Task<ArtistDetailDto> UpsertMyProfileAsync(
        Guid userId,
        UpsertArtistProfileRequest request,
        CancellationToken ct = default)
    {
        var areaExists = await db.Areas.AnyAsync(a => a.Id == request.AreaId && a.CityId == request.CityId && a.IsActive, ct);
        if (!areaExists)
            throw new BusinessRuleException("Selected area does not belong to the selected city.");

        var distinctCategoryIds = request.CategoryIds.Distinct().ToList();
        var validCategoriesCount = await db.ServiceCategories
            .CountAsync(c => distinctCategoryIds.Contains(c.Id) && c.IsActive, ct);
        if (validCategoriesCount != distinctCategoryIds.Count)
            throw new BusinessRuleException("One or more selected categories are invalid.");

        var profile = await db.ArtistProfiles
            .Include(a => a.ArtistCategories)
            .FirstOrDefaultAsync(a => a.UserId == userId, ct);

        if (profile is null)
        {
            var slug = await GenerateUniqueSlugAsync(request.BusinessName, ct);
            profile = new ArtistProfile
            {
                UserId = userId,
                Slug = slug,
                ProfileStatus = ProfileStatus.Draft
            };
            db.ArtistProfiles.Add(profile);
        }

        profile.CityId = request.CityId;
        profile.AreaId = request.AreaId;
        profile.BusinessName = request.BusinessName.Trim();
        profile.About = request.About?.Trim();
        profile.ArtistType = request.ArtistType;
        profile.AddressLine = request.AddressLine?.Trim();
        profile.WhatsAppNumber = request.WhatsAppNumber?.Trim();
        profile.IsHomeServiceAvailable = request.IsHomeServiceAvailable;
        profile.IsSalonServiceAvailable = request.IsSalonServiceAvailable;

        profile.ArtistCategories.Clear();
        foreach (var catId in distinctCategoryIds)
        {
            profile.ArtistCategories.Add(new ArtistCategory
            {
                ArtistProfileId = profile.Id,
                ServiceCategoryId = catId
            });
        }

        await db.SaveChangesAsync(ct);
        return await GetMyProfileAsync(userId, ct);
    }

    public async Task SubmitForApprovalAsync(Guid userId, CancellationToken ct = default)
    {
        var profile = await db.ArtistProfiles
            .Include(a => a.Services)
            .FirstOrDefaultAsync(a => a.UserId == userId, ct)
            ?? throw new NotFoundException("Create your artist profile before submitting.");

        if (profile.ProfileStatus is not (ProfileStatus.Draft or ProfileStatus.Rejected))
            throw new BusinessRuleException($"Cannot submit profile from status '{profile.ProfileStatus}'.");

        if (!profile.Services.Any(s => s.IsActive))
            throw new BusinessRuleException("Add at least one active service before submitting for approval.");

        profile.ProfileStatus = ProfileStatus.PendingApproval;
        profile.SubmittedAtUtc = DateTime.UtcNow;
        profile.RejectionReason = null;

        await db.SaveChangesAsync(ct);
    }

    public async Task<ArtistServiceDto> AddServiceAsync(
        Guid userId,
        UpsertArtistServiceRequest request,
        CancellationToken ct = default)
    {
        var profile = await db.ArtistProfiles.FirstOrDefaultAsync(a => a.UserId == userId, ct)
            ?? throw new NotFoundException("Create your artist profile before adding services.");

        var category = await db.ServiceCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ServiceCategoryId && c.IsActive, ct)
            ?? throw new BusinessRuleException("Invalid service category.");

        var service = new ArtistService
        {
            ArtistProfileId = profile.Id,
            ServiceCategoryId = request.ServiceCategoryId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            PricePaise = request.PricePaise,
            DurationMinutes = request.DurationMinutes,
            IsActive = request.IsActive
        };

        db.ArtistServices.Add(service);
        await db.SaveChangesAsync(ct);
        await RecalculateStartingPriceAsync(profile.Id, ct);

        return new ArtistServiceDto(
            service.Id,
            service.ServiceCategoryId,
            category.NameEn,
            service.Name,
            service.Description,
            service.PricePaise,
            service.DurationMinutes,
            service.IsActive);
    }

    public async Task<ArtistServiceDto> UpdateServiceAsync(
        Guid userId,
        Guid serviceId,
        UpsertArtistServiceRequest request,
        CancellationToken ct = default)
    {
        var profile = await db.ArtistProfiles.AsNoTracking().FirstOrDefaultAsync(a => a.UserId == userId, ct)
            ?? throw new NotFoundException("Artist profile not found.");

        var service = await db.ArtistServices
            .FirstOrDefaultAsync(s => s.Id == serviceId && s.ArtistProfileId == profile.Id, ct)
            ?? throw new NotFoundException("Service not found.");

        var category = await db.ServiceCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ServiceCategoryId && c.IsActive, ct)
            ?? throw new BusinessRuleException("Invalid service category.");

        service.ServiceCategoryId = request.ServiceCategoryId;
        service.Name = request.Name.Trim();
        service.Description = request.Description?.Trim();
        service.PricePaise = request.PricePaise;
        service.DurationMinutes = request.DurationMinutes;
        service.IsActive = request.IsActive;

        await db.SaveChangesAsync(ct);
        await RecalculateStartingPriceAsync(profile.Id, ct);

        return new ArtistServiceDto(
            service.Id,
            service.ServiceCategoryId,
            category.NameEn,
            service.Name,
            service.Description,
            service.PricePaise,
            service.DurationMinutes,
            service.IsActive);
    }

    public async Task DeleteServiceAsync(Guid userId, Guid serviceId, CancellationToken ct = default)
    {
        var profile = await db.ArtistProfiles.AsNoTracking().FirstOrDefaultAsync(a => a.UserId == userId, ct)
            ?? throw new NotFoundException("Artist profile not found.");

        var service = await db.ArtistServices
            .FirstOrDefaultAsync(s => s.Id == serviceId && s.ArtistProfileId == profile.Id, ct)
            ?? throw new NotFoundException("Service not found.");

        service.IsDeleted = true;
        service.DeletedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        await RecalculateStartingPriceAsync(profile.Id, ct);
    }

    private async Task RecalculateStartingPriceAsync(Guid artistProfileId, CancellationToken ct)
    {
        var minPrice = await db.ArtistServices
            .Where(s => s.ArtistProfileId == artistProfileId && s.IsActive)
            .Select(s => (int?)s.PricePaise)
            .MinAsync(ct) ?? 0;

        await db.ArtistProfiles
            .Where(a => a.Id == artistProfileId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(a => a.StartingPricePaise, minPrice), ct);
    }

    private async Task<string> GenerateUniqueSlugAsync(string businessName, CancellationToken ct)
    {
        var baseSlug = NonAlphanumericRegex().Replace(businessName.Trim().ToLowerInvariant(), "-").Trim('-');
        if (string.IsNullOrEmpty(baseSlug))
            baseSlug = "artist";

        var slug = baseSlug;
        var suffix = 1;
        while (await db.ArtistProfiles.IgnoreQueryFilters().AnyAsync(a => a.Slug == slug, ct))
        {
            slug = $"{baseSlug}-{suffix++}";
        }
        return slug;
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumericRegex();
}
