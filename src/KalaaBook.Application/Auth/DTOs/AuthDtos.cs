using KalaaBook.Domain.Enums;

namespace KalaaBook.Application.Auth.DTOs;

/// <summary>
/// Request to send a 6-digit OTP to an Indian +91 phone number.
/// </summary>
public sealed record SendOtpRequest(string PhoneNumber);

/// <summary>
/// Response after sending an OTP.
/// </summary>
public sealed record SendOtpResponse(string Message, int ExpiresInSeconds);

/// <summary>
/// Request to verify an OTP and sign in (or register on first login).
/// </summary>
public sealed record VerifyOtpRequest(
    string PhoneNumber,
    string Otp,
    UserRole Role = UserRole.Customer);

/// <summary>
/// Request to rotate a refresh token.
/// </summary>
public sealed record RefreshTokenRequest(string RefreshToken);

/// <summary>
/// Request to revoke a refresh token on logout.
/// </summary>
public sealed record LogoutRequest(string RefreshToken);

/// <summary>
/// JWT access token + rotating refresh token pair.
/// </summary>
public sealed record AuthTokenResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc,
    UserProfileResponse User);

/// <summary>
/// Authenticated user profile returned by /api/v1/me and auth endpoints.
/// </summary>
public sealed record UserProfileResponse(
    Guid Id,
    string PhoneNumber,
    string? FullName,
    string? Email,
    string Role,
    string PreferredLanguage,
    bool IsActive,
    bool IsBlocked,
    DateTime? LastLoginAtUtc);
