using FluentValidation;
using KalaaBook.Application.Auth.DTOs;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Application.Auth.Validators;

public sealed class SendOtpRequestValidator : AbstractValidator<SendOtpRequest>
{
    public SendOtpRequestValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"^\+91[6-9]\d{9}$")
            .WithMessage("PhoneNumber must be a valid Indian E.164 number (+91XXXXXXXXXX).");
    }
}

public sealed class VerifyOtpRequestValidator : AbstractValidator<VerifyOtpRequest>
{
    public VerifyOtpRequestValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"^\+91[6-9]\d{9}$")
            .WithMessage("PhoneNumber must be a valid Indian E.164 number (+91XXXXXXXXXX).");

        RuleFor(x => x.Otp)
            .NotEmpty()
            .Matches(@"^\d{6}$")
            .WithMessage("Otp must be a 6-digit code.");

        RuleFor(x => x.Role)
            .Must(r => r is UserRole.Customer or UserRole.Artist)
            .WithMessage("Role must be Customer or Artist. Admin cannot self-register.");
    }
}

public sealed class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public sealed class LogoutRequestValidator : AbstractValidator<LogoutRequest>
{
    public LogoutRequestValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}
