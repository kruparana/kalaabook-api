using FluentValidation;
using KalaaBook.Application.Bookings.DTOs;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Application.Bookings.Validators;

public sealed class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        RuleFor(x => x.ArtistProfileId).NotEmpty();
        RuleFor(x => x.ArtistServiceId).NotEmpty();
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CustomerPhone)
            .NotEmpty()
            .Matches(@"^\+91[6-9]\d{9}$")
            .WithMessage("CustomerPhone must be a valid Indian E.164 number (+91XXXXXXXXXX).");
        RuleFor(x => x.CustomerNote).MaximumLength(500);
        RuleFor(x => x.ServiceAddress)
            .NotEmpty()
            .MaximumLength(400)
            .When(x => x.ServiceLocationType == ServiceLocationType.Home)
            .WithMessage("ServiceAddress is required for Home service.");
    }
}

public sealed class VerifyBookingPaymentRequestValidator : AbstractValidator<VerifyBookingPaymentRequest>
{
    public VerifyBookingPaymentRequestValidator()
    {
        RuleFor(x => x.RazorpayOrderId).NotEmpty();
        RuleFor(x => x.RazorpayPaymentId).NotEmpty();
        RuleFor(x => x.RazorpaySignature).NotEmpty();
    }
}

public sealed class DeclineBookingRequestValidator : AbstractValidator<DeclineBookingRequest>
{
    public DeclineBookingRequestValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public sealed class CancelBookingRequestValidator : AbstractValidator<CancelBookingRequest>
{
    public CancelBookingRequestValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}
