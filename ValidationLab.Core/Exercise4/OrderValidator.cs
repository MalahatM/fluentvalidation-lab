using FluentValidation;

namespace ValidationLab.Core.Exercise4;

public class OrderValidator : AbstractValidator<Order>
{
    public OrderValidator()
    {
        RuleFor(o => o.Customer)
            .NotNull()
            .WithMessage("Kund måste anges.")
            .SetValidator(new CustomerValidator());

        RuleFor(o => o.Lines)
            .NotEmpty()
            .WithMessage("En order måste ha minst en rad.");

        RuleForEach(o => o.Lines)
            .NotNull()
            .WithMessage("Orderraden får inte vara tom.")
            .SetValidator(new OrderLineValidator());

        RuleFor(o => o)
            .Must(o => o.Lines.Sum(
                l => l.Quantity * l.UnitPrice) <= 50000)
            .WithMessage("Orderns totalbelopp får inte överstiga 50 000 kr.")
            .When(o => o.Lines != null &&
                       o.Lines.All(l => l != null));

        RuleFor(o => o.Lines)
            .Must(lines => lines
                .Select(l => l.ProductName.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count() == lines.Count)
            .WithMessage("Samma produkt får inte förekomma på flera rader.")
            .When(o => o.Lines != null &&
                       o.Lines.All(l => l != null &&
                                       l.ProductName != null));
    }
}