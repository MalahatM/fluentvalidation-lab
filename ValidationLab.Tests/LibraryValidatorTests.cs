using FluentValidation;
using FluentValidation.TestHelper;
using ValidationLab.Core.Exercise1;
using ValidationLab.Core.Exercise5;
using Xunit;

namespace ValidationLab.Tests;

public class LibraryValidatorTests
{
    private Book CreateValidBook()
    {
        return new Book
        {
            Title = "Clean Code",
            Author = "Robert Martin",
            Year = 2008,
            ISBN = "9780132350884"
        };
    }

    private Member CreateValidMember()
    {
        return new Member
        {
            FirstName = "Anna",
            LastName = "Svensson",
            Email = "anna@example.com",
            PhoneNumber = "0701234567",
            Age = 25,
            PostalCode = "41296",
            MembershipType = MembershipType.Bas
        };
    }

    [Fact]
    public void Valid_Book_Should_Have_No_Errors()
    {
        var validator = new BookValidator();

        var result = validator.TestValidate(CreateValidBook());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Empty_Title_Should_Give_Error()
    {
        var book = CreateValidBook();
        book.Title = "";

        var validator = new BookValidator();

        var result = validator.TestValidate(book);

        result.ShouldHaveValidationErrorFor(b => b.Title);
    }

    [Fact]
    public void Empty_Author_Should_Give_Error()
    {
        var book = CreateValidBook();
        book.Author = "";

        var validator = new BookValidator();

        var result = validator.TestValidate(book);

        result.ShouldHaveValidationErrorFor(b => b.Author);
    }

    [Fact]
    public void Future_Year_Should_Give_Error()
    {
        var book = CreateValidBook();
        book.Year = DateTime.Today.Year + 1;

        var validator = new BookValidator();

        var result = validator.TestValidate(book);

        result.ShouldHaveValidationErrorFor(b => b.Year);
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345")]
    [InlineData("9780132350885")]
    [InlineData("ABCDEFGHIJKLM")]
    public void Invalid_ISBN_Should_Give_Error(string isbn)
    {
        var book = CreateValidBook();
        book.ISBN = isbn;

        var validator = new BookValidator();

        var result = validator.TestValidate(book);

        result.ShouldHaveValidationErrorFor(b => b.ISBN);
    }

    [Fact]
    public void Duplicate_ISBN_Should_Give_Error()
    {
        var existingBooks = new List<Book>
        {
            CreateValidBook()
        };

        var validator = new BookValidator(existingBooks);

        var result = validator.TestValidate(CreateValidBook());

        result.ShouldHaveValidationErrorFor(b => b.ISBN)
            .WithErrorMessage("ISBN finns redan i biblioteket.");
    }

    [Fact]
    public void Valid_Member_Should_Have_No_Errors()
    {
        var validator = new MemberValidator();

        var result = validator.TestValidate(CreateValidMember());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Invalid_Member_Email_Should_Give_Error()
    {
        var member = CreateValidMember();
        member.Email = "invalid-email";

        var validator = new MemberValidator();

        var result = validator.TestValidate(member);

        result.ShouldHaveValidationErrorFor(m => m.Email);
    }

    [Fact]
    public void Invalid_Magazine_Should_Give_Error()
    {
        var magazine = new Magazine
        {
            Title = "",
            Year = DateTime.Today.Year + 1,
            IssueNumber = 0
        };

        var validator = new MagazineValidator();

        var result = validator.TestValidate(magazine);

        result.ShouldHaveValidationErrorFor(m => m.Title);
        result.ShouldHaveValidationErrorFor(m => m.Year);
        result.ShouldHaveValidationErrorFor(m => m.IssueNumber);
    }

    [Fact]
    public void Invalid_Book_Should_Not_Be_Added()
    {
        var library = new Library();

        var book = CreateValidBook();
        book.ISBN = "12345";

        Assert.Throws<ValidationException>(
            () => library.AddBook(book));

        Assert.Empty(library.Books);
    }

    [Fact]
    public void Invalid_Member_Should_Not_Be_Added()
    {
        var library = new Library();

        var member = CreateValidMember();
        member.Email = "invalid";

        Assert.Throws<ValidationException>(
            () => library.AddMember(member));

        Assert.Empty(library.Members);
    }

    [Theory]
    [InlineData(4, true)]
    [InlineData(5, false)]
    public void Loan_Limit_Should_Be_Validated(
        int loanCount, bool expectedValid)
    {
        var member = CreateValidMember();
        var book = CreateValidBook();

        var existingLoans = new List<Loan>();

        for (int i = 0; i < loanCount; i++)
        {
            existingLoans.Add(new Loan
            {
                Member = member,
                Book = new Book()
            });
        }

        var validator = new LoanValidator(
            existingLoans,
            new List<Member> { member },
            new List<Book> { book }
        );

        var loan = new Loan
        {
            Member = member,
            Book = book
        };

        var result = validator.TestValidate(loan);

        Assert.Equal(expectedValid, result.IsValid);

        if (!expectedValid)
        {
            result.ShouldHaveValidationErrorFor(l => l.Member)
                .WithErrorMessage(
                    "En medlem får låna högst 5 böcker.");
        }
    }
}