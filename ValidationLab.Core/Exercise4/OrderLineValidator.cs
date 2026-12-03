using FluentValidation;

namespace ValidationLab.Core.Exercise4;

public class OrderLineValidator : AbstractValidator<OrderLine>
{
    public OrderLineValidator()
    {
        RuleFor(l => l.ProductName)
            .NotEmpty()
            .WithMessage("Produktnamn måste fyllas i.");

        RuleFor(l => l.Quantity)
            .GreaterThan(0)
            .WithMessage("Antal måste vara större än 0.");

        RuleFor(l => l.UnitPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Priset får inte vara negativt.");
    }
}