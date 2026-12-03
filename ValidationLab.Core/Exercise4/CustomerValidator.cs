using FluentValidation;

namespace ValidationLab.Core.Exercise4;

public class CustomerValidator : AbstractValidator<Customer>
{
    public CustomerValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("Kundens namn måste fyllas i.");

        RuleFor(c => c.Email)
            .NotEmpty()
            .EmailAddress()
            .WithMessage("Ogiltig e-postadress.");

        RuleFor(c => c.Address)
            .NotNull()
            .WithMessage("Adress måste anges.")
            .SetValidator(new AddressValidator());

        When(c => c.IsCompany, () =>
        {
            RuleFor(c => c.CompanyName)
                .NotEmpty()
                .WithMessage("Företagsnamn måste fyllas i.");

            RuleFor(c => c.OrgNumber)
                .NotEmpty()
                .WithMessage("Organisationsnummer måste fyllas i.")
                .Matches(@"^[0-9]{6}-[0-9]{4}$")
                .WithMessage("Ogiltigt organisationsnummer.");
        });
    }
}