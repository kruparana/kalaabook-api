namespace KalaaBook.Application.Admin.DTOs;

public sealed record AdminArtistListItemDto(
    Guid Id,
    Guid UserId,
    string PhoneNumber,
    string BusinessName,
    string Slug,
    string CityNameEn,
    string AreaNameEn,
    string ProfileStatus,
    bool IsVerified,
    DateTime? SubmittedAtUtc,
    DateTime? ApprovedAtUtc,
    string? RejectionReason);

public sealed record RejectArtistRequest(string Reason);

public sealed record VerifyArtistRequest(bool IsVerified);

public sealed record CreateCityRequest(
    string NameEn,
    string NameGu,
    string StateEn,
    string StateGu,
    string Slug,
    int DisplayOrder = 1);

public sealed record CreateAreaRequest(
    Guid CityId,
    string NameEn,
    string NameGu,
    int DisplayOrder = 1);

public sealed record CreateCategoryRequest(
    string NameEn,
    string NameGu,
    string Slug,
    string? IconUrl,
    int DisplayOrder = 1);

public sealed record PlatformSettingsDto(
    int BookingFeePaise,
    int GstRateBps,
    bool IsFeeInclusiveOfGst,
    int RequestExpiryHours,
    int OtpExpiryMinutes,
    int MaxOtpAttempts,
    int MaxPortfolioImages,
    string SupportPhone,
    string SupportEmail);

public sealed record UpdatePlatformSettingsRequest(
    int BookingFeePaise,
    int GstRateBps,
    bool IsFeeInclusiveOfGst,
    int RequestExpiryHours,
    int OtpExpiryMinutes,
    int MaxOtpAttempts,
    int MaxPortfolioImages,
    string SupportPhone,
    string SupportEmail);
