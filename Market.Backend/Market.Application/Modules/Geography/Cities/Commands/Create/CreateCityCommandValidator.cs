using Market.Domain.Entities.Geography;

namespace Market.Application.Modules.Geography.Cities.Commands.Create;

public sealed class CreateCityCommandValidator : AbstractValidator<CreateCityCommand>
{
    public CreateCityCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(CityEntity.Constraints.NameMaxLength);

        RuleFor(x => x.CountryCode)
            .NotEmpty()
            .Length(CityEntity.Constraints.CountryCodeLength)
            .Matches("^[A-Za-z]{2}$")
            .WithMessage("CountryCode must be a 2-letter ISO code (e.g. BA).");
    }
}