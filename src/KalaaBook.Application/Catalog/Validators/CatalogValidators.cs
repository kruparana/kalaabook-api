using FluentValidation;
using KalaaBook.Application.Catalog.DTOs;

namespace KalaaBook.Application.Catalog.Validators;

public sealed class UpsertArtistProfileRequestValidator : AbstractValidator<UpsertArtistProfileRequest>
{
    public UpsertArtistProfileRequestValidator()
    {
        RuleFor(x => x.CityId).NotEmpty();
        RuleFor(x => x.AreaId).NotEmpty();
        RuleFor(x => x.BusinessName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.About).MaximumLength(2000);
        RuleFor(x => x.AddressLine).MaximumLength(300);
        RuleFor(x => x.WhatsAppNumber)
            .Matches(@"^\+91[6-9]\d{9}$")
            .When(x => !string.IsNullOrWhiteSpace(x.WhatsAppNumber))
            .WithMessage("WhatsAppNumber must be a valid Indian E.164 number (+91XXXXXXXXXX).");
        RuleFor(x => x.CategoryIds).NotEmpty().WithMessage("Select at least one service category.");
        RuleFor(x => x)
            .Must(x => x.IsHomeServiceAvailable || x.IsSalonServiceAvailable)
            .WithMessage("At least one service location (Home or Salon) must be enabled.");
    }
}

public sealed class UpsertArtistServiceRequestValidator : AbstractValidator<UpsertArtistServiceRequest>
{
    public UpsertArtistServiceRequestValidator()
    {
        RuleFor(x => x.ServiceCategoryId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.PricePaise).GreaterThan(0);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(15, 720);
    }
}
