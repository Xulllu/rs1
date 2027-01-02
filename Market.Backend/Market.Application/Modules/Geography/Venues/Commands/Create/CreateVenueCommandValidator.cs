using Market.Domain.Entities.Geography;

namespace Market.Application.Modules.Geography.Venues.Commands.Create;

public sealed class CreateVenueCommandValidator : AbstractValidator<CreateVenueCommand>
{
    public CreateVenueCommandValidator()
    {
        RuleFor(x => x.CityPublicId)
            .NotEqual(Guid.Empty);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(VenueEntity.Constraints.NameMaxLength);

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(VenueEntity.Constraints.AddressMaxLength);

        RuleFor(x => x.Capacity)
            .GreaterThan(0)
            .LessThanOrEqualTo(500_000);// "_" is used to improve readability of large numbers in C#.

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90m, 90m)
            .When(x => x.Latitude.HasValue);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180m, 180m)
            .When(x => x.Longitude.HasValue);

        RuleFor(x => x)
            .Must(x => x.Latitude.HasValue == x.Longitude.HasValue)
            .WithMessage("Both Latitude and Longitude must be provided together, or both not provided.");
    }
}