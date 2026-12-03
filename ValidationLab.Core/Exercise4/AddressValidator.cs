using FluentValidation;

namespace ValidationLab.Core.Exercise4;

public class AddressValidator : AbstractValidator<Address>
{
    public AddressValidator()
    {
        RuleFor(a => a.Street)
            .NotEmpty()
            .WithMessage("Gatuadress måste fyllas i.");

        RuleFor(a => a.City)
            .NotEmpty()
            .WithMessage("Stad måste fyllas i.");

        RuleFor(a => a.PostalCode)
            .NotEmpty()
            .Matches(@"^[0-9]{3} ?[0-9]{2}$")
            .WithMessage("Ogiltigt postnummer.");
    }
}