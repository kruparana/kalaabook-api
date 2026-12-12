using System.Text.Json;
using KalaaBook.Application.Admin.DTOs;
using KalaaBook.Application.Admin.Interfaces;
using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Common.Exceptions;
using KalaaBook.Application.Common.Models;
using KalaaBook.Domain.Entities;
using KalaaBook.Domain.Enums;
using KalaaBook.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KalaaBook.Infrastructure.Admin;

public sealed class AdminService(AppDbContext db) : IAdminService
{
    public async Task<PagedResponse<AdminArtistListItemDto>> GetArtistsAsync(
        ProfileStatus? status,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var q = db.ArtistProfiles.AsNoTracking();
        if (status.HasValue)
            q = q.Where(a => a.ProfileStatus == status.Value);

        var totalCount = await q.CountAsync(ct);

        var items = await q
            .OrderByDescending(a => a.SubmittedAtUtc ?? a.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AdminArtistListItemDto(
                a.Id,
                a.UserId,
                a.User.PhoneNumber,
                a.BusinessName,
                a.Slug,
                a.City.NameEn,
                a.Area.NameEn,
                a.ProfileStatus.ToString(),
                a.IsVerified,
                a.SubmittedAtUtc,
                a.ApprovedAtUtc,
                a.RejectionReason))
            .ToListAsync(ct);

        return new PagedResponse<AdminArtistListItemDto>(items, page, pageSize, totalCount);
    }

    public async Task ApproveArtistAsync(Guid adminUserId, Guid artistId, string? ip, CancellationToken ct = default)
    {
        var artist = await db.ArtistProfiles.FirstOrDefaultAsync(a => a.Id == artistId, ct)
            ?? throw new NotFoundException("Artist profile not found.");

        var oldStatus = artist.ProfileStatus.ToString();
        artist.ProfileStatus = ProfileStatus.Approved;
        artist.ApprovedAtUtc = DateTime.UtcNow;
        artist.RejectionReason = null;

        db.AuditLogs.Add(new AuditLog
        {
            ActorUserId = adminUserId,
            Action = "ArtistApproved",
            EntityType = nameof(ArtistProfile),
            EntityId = artist.Id.ToString(),
            OldValuesJson = JsonSerializer.Serialize(new { ProfileStatus = oldStatus }),
            NewValuesJson = JsonSerializer.Serialize(new { ProfileStatus = ProfileStatus.Approved.ToString() }),
            Ip = ip
        });

        await db.SaveChangesAsync(ct);
    }

    public async Task RejectArtistAsync(
        Guid adminUserId,
        Guid artistId,
        RejectArtistRequest request,
        string? ip,
        CancellationToken ct = default)
    {
        var artist = await db.ArtistProfiles.FirstOrDefaultAsync(a => a.Id == artistId, ct)
            ?? throw new NotFoundException("Artist profile not found.");

        var oldStatus = artist.ProfileStatus.ToString();
        artist.ProfileStatus = ProfileStatus.Rejected;
        artist.RejectionReason = request.Reason.Trim();

        db.AuditLogs.Add(new AuditLog
        {
            ActorUserId = adminUserId,
            Action = "ArtistRejected",
            EntityType = nameof(ArtistProfile),
            EntityId = artist.Id.ToString(),
            OldValuesJson = JsonSerializer.Serialize(new { ProfileStatus = oldStatus }),
            NewValuesJson = JsonSerializer.Serialize(new { ProfileStatus = ProfileStatus.Rejected.ToString(), artist.RejectionReason }),
            Ip = ip
        });

        await db.SaveChangesAsync(ct);
    }

    public async Task SetArtistVerificationAsync(
        Guid adminUserId,
        Guid artistId,
        VerifyArtistRequest request,
        string? ip,
        CancellationToken ct = default)
    {
        var artist = await db.ArtistProfiles.FirstOrDefaultAsync(a => a.Id == artistId, ct)
            ?? throw new NotFoundException("Artist profile not found.");

        var oldVerified = artist.IsVerified;
        artist.IsVerified = request.IsVerified;

        db.AuditLogs.Add(new AuditLog
        {
            ActorUserId = adminUserId,
            Action = request.IsVerified ? "ArtistVerified" : "ArtistUnverified",
            EntityType = nameof(ArtistProfile),
            EntityId = artist.Id.ToString(),
            OldValuesJson = JsonSerializer.Serialize(new { IsVerified = oldVerified }),
            NewValuesJson = JsonSerializer.Serialize(new { request.IsVerified }),
            Ip = ip
        });

        await db.SaveChangesAsync(ct);
    }

    public async Task<CityDto> CreateCityAsync(CreateCityRequest request, CancellationToken ct = default)
    {
        if (await db.Cities.IgnoreQueryFilters().AnyAsync(c => c.Slug == request.Slug, ct))
            throw new ConflictException($"City slug '{request.Slug}' already exists.");

        var city = new City
        {
            NameEn = request.NameEn.Trim(),
            NameGu = request.NameGu.Trim(),
            StateEn = request.StateEn.Trim(),
            StateGu = request.StateGu.Trim(),
            Slug = request.Slug.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = true
        };

        db.Cities.Add(city);
        await db.SaveChangesAsync(ct);

        return new CityDto(city.Id, city.NameEn, city.NameGu, city.StateEn, city.StateGu, city.Slug, []);
    }

    public async Task<AreaDto> CreateAreaAsync(CreateAreaRequest request, CancellationToken ct = default)
    {
        if (!await db.Cities.AnyAsync(c => c.Id == request.CityId, ct))
            throw new NotFoundException("City not found.");

        var area = new Area
        {
            CityId = request.CityId,
            NameEn = request.NameEn.Trim(),
            NameGu = request.NameGu.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = true
        };

        db.Areas.Add(area);
        await db.SaveChangesAsync(ct);

        return new AreaDto(area.Id, area.NameEn, area.NameGu, area.DisplayOrder);
    }

    public async Task<ServiceCategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        if (await db.ServiceCategories.IgnoreQueryFilters().AnyAsync(c => c.Slug == request.Slug, ct))
            throw new ConflictException($"Category slug '{request.Slug}' already exists.");

        var category = new ServiceCategory
        {
            NameEn = request.NameEn.Trim(),
            NameGu = request.NameGu.Trim(),
            Slug = request.Slug.Trim(),
            IconUrl = request.IconUrl?.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = true
        };

        db.ServiceCategories.Add(category);
        await db.SaveChangesAsync(ct);

        return new ServiceCategoryDto(category.Id, category.NameEn, category.NameGu, category.Slug, category.IconUrl, category.DisplayOrder);
    }

    public async Task<PlatformSettingsDto> GetSettingsAsync(CancellationToken ct = default)
    {
        var s = await db.PlatformSettings.AsNoTracking().FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("PlatformSettings not initialized.");

        return MapSettings(s);
    }

    public async Task<PlatformSettingsDto> UpdateSettingsAsync(
        Guid adminUserId,
        UpdatePlatformSettingsRequest request,
        string? ip,
        CancellationToken ct = default)
    {
        var s = await db.PlatformSettings.FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("PlatformSettings not initialized.");

        var oldJson = JsonSerializer.Serialize(MapSettings(s));

        s.BookingFeePaise = request.BookingFeePaise;
        s.GstRateBps = request.GstRateBps;
        s.IsFeeInclusiveOfGst = request.IsFeeInclusiveOfGst;
        s.RequestExpiryHours = request.RequestExpiryHours;
        s.OtpExpiryMinutes = request.OtpExpiryMinutes;
        s.MaxOtpAttempts = request.MaxOtpAttempts;
        s.MaxPortfolioImages = request.MaxPortfolioImages;
        s.SupportPhone = request.SupportPhone.Trim();
        s.SupportEmail = request.SupportEmail.Trim();

        var newDto = MapSettings(s);

        db.AuditLogs.Add(new AuditLog
        {
            ActorUserId = adminUserId,
            Action = "PlatformSettingsUpdated",
            EntityType = nameof(PlatformSettings),
            EntityId = s.Id.ToString(),
            OldValuesJson = oldJson,
            NewValuesJson = JsonSerializer.Serialize(newDto),
            Ip = ip
        });

        await db.SaveChangesAsync(ct);
        return newDto;
    }

    private static PlatformSettingsDto MapSettings(PlatformSettings s) => new(
        s.BookingFeePaise,
        s.GstRateBps,
        s.IsFeeInclusiveOfGst,
        s.RequestExpiryHours,
        s.OtpExpiryMinutes,
        s.MaxOtpAttempts,
        s.MaxPortfolioImages,
        s.SupportPhone,
        s.SupportEmail);
}
