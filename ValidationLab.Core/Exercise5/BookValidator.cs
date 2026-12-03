using FluentValidation;

namespace ValidationLab.Core.Exercise5;

public class BookValidator : AbstractValidator<Book>
{
    public BookValidator(IEnumerable<Book>? existingBooks = null)
    {
        Include(new LibraryItemValidator<Book>());

        RuleFor(b => b.Author)
            .NotEmpty()
            .WithMessage("Författare måste fyllas i.");

        RuleFor(b => b.ISBN)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("ISBN måste fyllas i.")
            .Must(IsValidISBN)
            .WithMessage("Ogiltigt ISBN-13.")
            .Must(isbn => existingBooks == null ||
                !existingBooks.Any(b => b.ISBN == isbn))
            .WithMessage("ISBN finns redan i biblioteket.");
    }

    private static bool IsValidISBN(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return false;

        if (isbn.Length != 13)
            return false;

        if (!isbn.All(c => c >= '0' && c <= '9'))
            return false;

        int sum = 0;

        for (int i = 0; i < isbn.Length; i++)
        {
            int digit = isbn[i] - '0';
            int weight = i % 2 == 0 ? 1 : 3;

            sum += digit * weight;
        }

        return sum % 10 == 0;
    }
}