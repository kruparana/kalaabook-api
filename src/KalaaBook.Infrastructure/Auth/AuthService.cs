using System.Security.Cryptography;
using KalaaBook.Application.Auth.DTOs;
using KalaaBook.Application.Auth.Interfaces;
using KalaaBook.Application.Common.Exceptions;
using KalaaBook.Domain.Entities;
using KalaaBook.Domain.Enums;
using KalaaBook.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace KalaaBook.Infrastructure.Auth;

public sealed class AuthService(
    AppDbContext db,
    ISmsSender smsSender,
    IJwtTokenService jwtTokenService,
    IOptions<JwtOptions> jwtOptions) : IAuthService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<SendOtpResponse> SendOtpAsync(
        SendOtpRequest request,
        string? requestIp,
        CancellationToken ct = default)
    {
        var settings = await db.PlatformSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        var expiryMinutes = settings?.OtpExpiryMinutes ?? 5;
        var windowStart = DateTime.UtcNow.AddMinutes(-10);

        var recentPhoneCount = await db.OtpCodes
            .CountAsync(x => x.PhoneNumber == request.PhoneNumber && x.CreatedAtUtc >= windowStart, ct);

        if (recentPhoneCount >= 3)
            throw new BusinessRuleException("Too many OTP requests for this phone number. Please try again later.");

        if (!string.IsNullOrWhiteSpace(requestIp))
        {
            var recentIpCount = await db.OtpCodes
                .CountAsync(x => x.RequestIp == requestIp && x.CreatedAtUtc >= windowStart, ct);

            if (recentIpCount >= 3)
                throw new BusinessRuleException("Too many OTP requests from this IP address. Please try again later.");
        }

        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        var codeHash = jwtTokenService.HashToken($"{request.PhoneNumber}:{otp}");

        db.OtpCodes.Add(new OtpCode
        {
            PhoneNumber = request.PhoneNumber,
            CodeHash = codeHash,
            Purpose = OtpPurpose.Login,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(expiryMinutes),
            AttemptCount = 0,
            IsUsed = false,
            RequestIp = requestIp
        });

        await db.SaveChangesAsync(ct);
        await smsSender.SendOtpAsync(request.PhoneNumber, otp, ct);

        return new SendOtpResponse("OTP sent successfully.", expiryMinutes * 60);
    }

    public async Task<AuthTokenResponse> VerifyOtpAsync(
        VerifyOtpRequest request,
        string? requestIp,
        CancellationToken ct = default)
    {
        if (request.Role == UserRole.Admin)
            throw new ForbiddenException("Admin accounts cannot self-register.");

        var settings = await db.PlatformSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        var maxAttempts = settings?.MaxOtpAttempts ?? 5;

        var otpRecord = await db.OtpCodes
            .Where(x => x.PhoneNumber == request.PhoneNumber && !x.IsUsed)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(ct)
            ?? throw new UnauthorizedException("Invalid or expired OTP.");

        if (otpRecord.ExpiresAtUtc < DateTime.UtcNow)
            throw new UnauthorizedException("OTP has expired.");

        if (otpRecord.AttemptCount >= maxAttempts)
            throw new UnauthorizedException("Maximum OTP verification attempts exceeded.");

        var expectedHash = jwtTokenService.HashToken($"{request.PhoneNumber}:{request.Otp}");
        if (!CryptographicOperations.FixedTimeEquals(
                System.Text.Encoding.UTF8.GetBytes(otpRecord.CodeHash),
                System.Text.Encoding.UTF8.GetBytes(expectedHash)))
        {
            otpRecord.AttemptCount++;
            await db.SaveChangesAsync(ct);
            throw new UnauthorizedException("Invalid OTP.");
        }

        otpRecord.IsUsed = true;

        var user = await db.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber, ct);
        if (user is null)
        {
            user = new User
            {
                PhoneNumber = request.PhoneNumber,
                Role = request.Role,
                PreferredLanguage = "en",
                IsActive = true
            };
            db.Users.Add(user);
        }

        if (user.IsBlocked || !user.IsActive)
            throw new ForbiddenException("Your account is blocked or inactive.");

        user.LastLoginAtUtc = DateTime.UtcNow;

        var response = await IssueTokensAsync(user, requestIp, ct);
        await db.SaveChangesAsync(ct);

        return response;
    }

    public async Task<AuthTokenResponse> RefreshTokenAsync(
        RefreshTokenRequest request,
        string? requestIp,
        CancellationToken ct = default)
    {
        var tokenHash = jwtTokenService.HashToken(request.RefreshToken);
        var existing = await db.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        if (existing.RevokedAtUtc is not null || existing.ExpiresAtUtc < DateTime.UtcNow)
            throw new UnauthorizedException("Refresh token is expired or revoked.");

        if (existing.User.IsBlocked || !existing.User.IsActive)
            throw new ForbiddenException("Your account is blocked or inactive.");

        var response = await IssueTokensAsync(existing.User, requestIp, ct);

        existing.RevokedAtUtc = DateTime.UtcNow;
        existing.ReplacedByTokenHash = jwtTokenService.HashToken(response.RefreshToken);

        await db.SaveChangesAsync(ct);
        return response;
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken ct = default)
    {
        var tokenHash = jwtTokenService.HashToken(request.RefreshToken);
        var existing = await db.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);
        if (existing is not null && existing.RevokedAtUtc is null)
        {
            existing.RevokedAtUtc = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task<UserProfileResponse> GetMeAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("User not found.");

        return MapUser(user);
    }

    private Task<AuthTokenResponse> IssueTokensAsync(User user, string? requestIp, CancellationToken ct)
    {
        var (accessToken, accessExpiresAtUtc) = jwtTokenService.GenerateAccessToken(user);
        var refreshToken = jwtTokenService.GenerateRefreshToken();
        var refreshExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays);

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = jwtTokenService.HashToken(refreshToken),
            ExpiresAtUtc = refreshExpiresAtUtc,
            CreatedByIp = requestIp
        });

        return Task.FromResult(new AuthTokenResponse(
            accessToken,
            accessExpiresAtUtc,
            refreshToken,
            refreshExpiresAtUtc,
            MapUser(user)));
    }

    private static UserProfileResponse MapUser(User user) => new(
        user.Id,
        user.PhoneNumber,
        user.FullName,
        user.Email,
        user.Role.ToString(),
        user.PreferredLanguage,
        user.IsActive,
        user.IsBlocked,
        user.LastLoginAtUtc);
}
