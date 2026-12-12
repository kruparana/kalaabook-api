using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Catalog.Interfaces;
using KalaaBook.Application.Common.Exceptions;
using KalaaBook.Domain.Entities;
using KalaaBook.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KalaaBook.Infrastructure.Catalog;

public sealed class PortfolioService(AppDbContext db, IFileStorageService storage) : IPortfolioService
{
    private static readonly HashSet<string> AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    public async Task<ArtistPortfolioImageDto> UploadImageAsync(
        Guid artistUserId,
        Stream fileStream,
        string fileName,
        long fileSizeBytes,
        string? caption,
        int displayOrder,
        CancellationToken ct = default)
    {
        if (fileSizeBytes <= 0 || fileSizeBytes > MaxFileSizeBytes)
            throw new BusinessRuleException("Image size must be between 1 byte and 5 MB.");

        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new BusinessRuleException("Only .jpg, .jpeg, .png, and .webp images are allowed.");

        var profile = await db.ArtistProfiles.FirstOrDefaultAsync(a => a.UserId == artistUserId, ct)
            ?? throw new NotFoundException("Create your artist profile before uploading portfolio images.");

        var settings = await db.PlatformSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        var maxImages = settings?.MaxPortfolioImages ?? 20;

        var currentCount = await db.ArtistPortfolioImages.CountAsync(i => i.ArtistProfileId == profile.Id, ct);
        if (currentCount >= maxImages)
            throw new BusinessRuleException($"Maximum {maxImages} portfolio images allowed.");

        var (storageKey, publicUrl) = await storage.SaveAsync(fileStream, fileName, $"portfolio/{profile.Id}", ct);

        var image = new ArtistPortfolioImage
        {
            ArtistProfileId = profile.Id,
            StorageKey = storageKey,
            ImageUrl = publicUrl,
            ThumbnailUrl = publicUrl,
            Caption = caption?.Trim(),
            Width = 0,
            Height = 0,
            DisplayOrder = displayOrder
        };

        db.ArtistPortfolioImages.Add(image);

        if (profile.CoverImageId is null)
            profile.CoverImageId = image.Id;

        await db.SaveChangesAsync(ct);

        return new ArtistPortfolioImageDto(
            image.Id,
            image.ImageUrl,
            image.ThumbnailUrl,
            image.Caption,
            image.Width,
            image.Height,
            image.DisplayOrder);
    }

    public async Task DeleteImageAsync(Guid artistUserId, Guid imageId, CancellationToken ct = default)
    {
        var profile = await db.ArtistProfiles.FirstOrDefaultAsync(a => a.UserId == artistUserId, ct)
            ?? throw new NotFoundException("Artist profile not found.");

        var image = await db.ArtistPortfolioImages
            .FirstOrDefaultAsync(i => i.Id == imageId && i.ArtistProfileId == profile.Id, ct)
            ?? throw new NotFoundException("Portfolio image not found.");

        image.IsDeleted = true;
        image.DeletedAtUtc = DateTime.UtcNow;

        if (profile.CoverImageId == image.Id)
            profile.CoverImageId = null;

        await db.SaveChangesAsync(ct);
    }

    public async Task SetCoverImageAsync(Guid artistUserId, Guid imageId, CancellationToken ct = default)
    {
        var profile = await db.ArtistProfiles.FirstOrDefaultAsync(a => a.UserId == artistUserId, ct)
            ?? throw new NotFoundException("Artist profile not found.");

        var exists = await db.ArtistPortfolioImages
            .AnyAsync(i => i.Id == imageId && i.ArtistProfileId == profile.Id, ct);

        if (!exists)
            throw new NotFoundException("Portfolio image not found.");

        profile.CoverImageId = imageId;
        await db.SaveChangesAsync(ct);
    }
}
