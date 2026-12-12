using KalaaBook.Application.Catalog.DTOs;

namespace KalaaBook.Application.Catalog.Interfaces;

public interface IFileStorageService
{
    Task<(string StorageKey, string PublicUrl)> SaveAsync(
        Stream content,
        string fileName,
        string folder,
        CancellationToken ct = default);

    Task DeleteAsync(string storageKey, CancellationToken ct = default);
}

public interface IPortfolioService
{
    Task<ArtistPortfolioImageDto> UploadImageAsync(
        Guid artistUserId,
        Stream fileStream,
        string fileName,
        long fileSizeBytes,
        string? caption,
        int displayOrder,
        CancellationToken ct = default);

    Task DeleteImageAsync(Guid artistUserId, Guid imageId, CancellationToken ct = default);
    Task SetCoverImageAsync(Guid artistUserId, Guid imageId, CancellationToken ct = default);
}
