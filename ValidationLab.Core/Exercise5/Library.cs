using FluentValidation;
using ValidationLab.Core.Exercise1;

namespace ValidationLab.Core.Exercise5;

public class Library
{
    private readonly List<Book> _books = new();
    private readonly List<Magazine> _magazines = new();
    private readonly List<Member> _members = new();
    private readonly List<Loan> _loans = new();

    public IReadOnlyList<Book> Books => _books.AsReadOnly();
    public IReadOnlyList<Magazine> Magazines => _magazines.AsReadOnly();
    public IReadOnlyList<Member> Members => _members.AsReadOnly();
    public IReadOnlyList<Loan> Loans => _loans.AsReadOnly();

    public void AddBook(Book book)
    {
        var validator = new BookValidator(_books);

        validator.ValidateAndThrow(book);

        _books.Add(book);
    }

    public void AddMagazine(Magazine magazine)
    {
        var validator = new MagazineValidator();

        validator.ValidateAndThrow(magazine);

        _magazines.Add(magazine);
    }

    public void AddMember(Member member)
    {
        var validator = new MemberValidator();

        validator.ValidateAndThrow(member);

        _members.Add(member);
    }

    public void BorrowBook(Member member, Book book)
    {
        var loan = new Loan
        {
            Member = member,
            Book = book,
            LoanDate = DateTime.Today
        };

        var validator = new LoanValidator(
            _loans,
            _members,
            _books
        );

        validator.ValidateAndThrow(loan);

        _loans.Add(loan);
    }

    public void ReturnBook(Member member, Book book)
    {
        _loans.RemoveAll(l =>
            l.Member == member && l.Book == book);
    }
}