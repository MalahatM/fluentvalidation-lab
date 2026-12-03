using FluentValidation;

namespace ValidationLab.Core.Exercise5;

public class LibraryItemValidator<T> : AbstractValidator<T>
    where T : LibraryItem
{
    public LibraryItemValidator()
    {
        RuleFor(i => i.Title)
            .NotEmpty()
            .WithMessage("Titel måste fyllas i.");

        RuleFor(i => i.Year)
            .InclusiveBetween(1, DateTime.Today.Year)
            .WithMessage("Ogiltigt publiceringsår.");
    }
}