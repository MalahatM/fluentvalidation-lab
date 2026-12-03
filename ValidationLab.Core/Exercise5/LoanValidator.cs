using FluentValidation;
using ValidationLab.Core.Exercise1;

namespace ValidationLab.Core.Exercise5;

public class LoanValidator : AbstractValidator<Loan>
{
    public LoanValidator(
        IEnumerable<Loan> existingLoans,
        IEnumerable<Member> members,
        IEnumerable<Book> books)
    {
        RuleFor(l => l.Member)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Medlem måste anges.")
            .Must(member => members.Contains(member))
            .WithMessage("Medlemmen finns inte i biblioteket.")
            .Must(member => existingLoans.Count(
                l => l.Member == member) < 5)
            .WithMessage("En medlem får låna högst 5 böcker.");

        RuleFor(l => l.Book)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Bok måste anges.")
            .Must(book => books.Contains(book))
            .WithMessage("Boken finns inte i biblioteket.")
            .Must(book => !existingLoans.Any(
                l => l.Book == book))
            .WithMessage("Boken är redan utlånad.");
    }
}