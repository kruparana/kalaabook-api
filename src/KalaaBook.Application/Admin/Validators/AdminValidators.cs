using FluentValidation;
using KalaaBook.Application.Admin.DTOs;

namespace KalaaBook.Application.Admin.Validators;

public sealed class RejectArtistRequestValidator : AbstractValidator<RejectArtistRequest>
{
    public RejectArtistRequestValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public sealed class CreateCityRequestValidator : AbstractValidator<CreateCityRequest>
{
    public CreateCityRequestValidator()
    {
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(100);
        RuleFor(x => x.NameGu).NotEmpty().MaximumLength(100);
        RuleFor(x => x.StateEn).NotEmpty().MaximumLength(100);
        RuleFor(x => x.StateGu).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(100).Matches("^[a-z0-9-]+$");
    }
}

public sealed class CreateAreaRequestValidator : AbstractValidator<CreateAreaRequest>
{
    public CreateAreaRequestValidator()
    {
        RuleFor(x => x.CityId).NotEmpty();
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(120);
        RuleFor(x => x.NameGu).NotEmpty().MaximumLength(120);
    }
}

public sealed class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(100);
        RuleFor(x => x.NameGu).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(100).Matches("^[a-z0-9-]+$");
    }
}

public sealed class UpdatePlatformSettingsRequestValidator : AbstractValidator<UpdatePlatformSettingsRequest>
{
    public UpdatePlatformSettingsRequestValidator()
    {
        RuleFor(x => x.BookingFeePaise).GreaterThanOrEqualTo(0);
        RuleFor(x => x.GstRateBps).InclusiveBetween(0, 5000);
        RuleFor(x => x.RequestExpiryHours).InclusiveBetween(1, 72);
        RuleFor(x => x.OtpExpiryMinutes).InclusiveBetween(1, 30);
        RuleFor(x => x.MaxOtpAttempts).InclusiveBetween(1, 10);
        RuleFor(x => x.MaxPortfolioImages).InclusiveBetween(1, 50);
        RuleFor(x => x.SupportPhone).NotEmpty().MaximumLength(20);
        RuleFor(x => x.SupportEmail).NotEmpty().EmailAddress().MaximumLength(200);
    }
}
