using KalaaBook.Application.Catalog.Interfaces;
using Microsoft.Extensions.Hosting;

namespace KalaaBook.Infrastructure.Catalog;

public sealed class LocalFileStorageService(IHostEnvironment environment) : IFileStorageService
{
    public async Task<(string StorageKey, string PublicUrl)> SaveAsync(
        Stream content,
        string fileName,
        string folder,
        CancellationToken ct = default)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        var key = $"{folder}/{Guid.CreateVersion7():N}{ext}";
        var root = Path.Combine(environment.ContentRootPath, "wwwroot", "uploads");
        var fullPath = Path.Combine(root, key.Replace('/', Path.DirectorySeparatorChar));

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(fs, ct);

        return (key, $"/uploads/{key}");
    }

    public Task DeleteAsync(string storageKey, CancellationToken ct = default)
    {
        var root = Path.Combine(environment.ContentRootPath, "wwwroot", "uploads");
        var fullPath = Path.Combine(root, storageKey.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }
}
