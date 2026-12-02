using FluentValidation;

namespace ValidationLab.Core.Exercise3;

public class PersonValidator : AbstractValidator<Person>
{
    public PersonValidator()
    {
        RuleFor(p => p.Pnr)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Personnummer måste fyllas i.")
            .Personnummer();
    }
}