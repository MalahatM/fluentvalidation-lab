using FluentValidation;

namespace ValidationLab.Core.Exercise5;

public class MagazineValidator : AbstractValidator<Magazine>
{
    public MagazineValidator()
    {
        Include(new LibraryItemValidator<Magazine>());

        RuleFor(m => m.IssueNumber)
            .GreaterThan(0)
            .WithMessage("Utgåvans nummer måste vara större än 0.");
    }
}