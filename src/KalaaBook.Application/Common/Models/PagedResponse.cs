namespace KalaaBook.Application.Common.Models;

/// <summary>
/// Consistent paged response wrapper for list endpoints.
/// </summary>
public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount);
