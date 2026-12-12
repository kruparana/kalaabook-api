using KalaaBook.Application.Auth.DTOs;
using KalaaBook.Domain.Entities;

namespace KalaaBook.Application.Auth.Interfaces;

public interface ISmsSender
{
    Task SendOtpAsync(string phoneNumber, string otp, CancellationToken ct = default);
}

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(User user);
    string GenerateRefreshToken();
    string HashToken(string token);
}

public interface IAuthService
{
    Task<SendOtpResponse> SendOtpAsync(SendOtpRequest request, string? requestIp, CancellationToken ct = default);
    Task<AuthTokenResponse> VerifyOtpAsync(VerifyOtpRequest request, string? requestIp, CancellationToken ct = default);
    Task<AuthTokenResponse> RefreshTokenAsync(RefreshTokenRequest request, string? requestIp, CancellationToken ct = default);
    Task LogoutAsync(LogoutRequest request, CancellationToken ct = default);
    Task<UserProfileResponse> GetMeAsync(Guid userId, CancellationToken ct = default);
}
