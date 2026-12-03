using FluentValidation;
using ValidationLab.Core.Exercise1;
using ValidationLab.Core.Exercise5;

namespace ValidationLab.App;

public class LibraryRegistration
{
    private static readonly Library _library = new();

    public static void Run()
    {
        while (true)
        {
            Console.WriteLine("\n--- Bibliotekssystem ---");
            Console.WriteLine("1. Lägg till bok");
            Console.WriteLine("2. Lägg till medlem");
            Console.WriteLine("3. Lägg till tidskrift");
            Console.WriteLine("4. Visa böcker");
            Console.WriteLine("5. Låna bok");
            Console.WriteLine("6. Lämna tillbaka bok");
            Console.WriteLine("7. Visa aktiva lån");
            Console.WriteLine("0. Tillbaka");

            try
            {
                switch (Ask("Välj: "))
                {
                    case "1":
                        AddBook();
                        break;

                    case "2":
                        AddMember();
                        break;

                    case "3":
                        AddMagazine();
                        break;

                    case "4":
                        ShowBooks();
                        break;

                    case "5":
                        BorrowBook();
                        break;

                    case "6":
                        ReturnBook();
                        break;

                    case "7":
                        ShowLoans();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Ogiltigt val.");
                        break;
                }
            }
            catch (ValidationException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                foreach (var error in ex.Errors)
                {
                    Console.WriteLine(error.ErrorMessage);
                }

                Console.ResetColor();
            }
        }
    }

    private static void AddBook()
    {
        var book = new Book
        {
            Title = Ask("Titel: "),
            Author = Ask("Författare: "),
            Year = AskInt("Publiceringsår: "),
            ISBN = Ask("ISBN-13: ")
        };

        _library.AddBook(book);

        Success("Boken har lagts till!");
    }

    private static void AddMember()
    {
        var member = new Member
        {
            FirstName = Ask("Förnamn: "),
            LastName = Ask("Efternamn: "),
            Email = Ask("E-post: "),
            PhoneNumber = Ask("Telefonnummer: "),
            Age = AskInt("Ålder: "),
            PostalCode = Ask("Postnummer: "),
            MembershipType = (MembershipType)AskInt(
                "1. Bas, 2. Premium, 3. Student: ")
        };

        _library.AddMember(member);

        Success("Medlemmen har registrerats!");
    }

    private static void AddMagazine()
    {
        var magazine = new Magazine
        {
            Title = Ask("Titel: "),
            Year = AskInt("Publiceringsår: "),
            IssueNumber = AskInt("Utgåvans nummer: ")
        };

        _library.AddMagazine(magazine);

        Success("Tidskriften har lagts till!");
    }

    private static void ShowBooks()
    {
        if (_library.Books.Count == 0)
        {
            Console.WriteLine("Inga böcker finns.");
            return;
        }

        foreach (var book in _library.Books)
        {
            Console.WriteLine(
                $"{book.Title} - {book.Author} - {book.ISBN}");
        }
    }

    private static void BorrowBook()
    {
        var member = FindMember();
        var book = FindBook();

        if (member == null || book == null)
        {
            Console.WriteLine("Medlem eller bok hittades inte.");
            return;
        }

        _library.BorrowBook(member, book);

        Success("Boken har lånats ut!");
    }

    private static void ReturnBook()
    {
        var member = FindMember();
        var book = FindBook();

        if (member == null || book == null)
        {
            Console.WriteLine("Medlem eller bok hittades inte.");
            return;
        }

        if (!_library.Loans.Any(l =>
            l.Member == member && l.Book == book))
        {
            Console.WriteLine("Inget aktivt lån hittades.");
            return;
        }

        _library.ReturnBook(member, book);

        Success("Boken har lämnats tillbaka!");
    }

    private static void ShowLoans()
    {
        if (_library.Loans.Count == 0)
        {
            Console.WriteLine("Inga aktiva lån.");
            return;
        }

        foreach (var loan in _library.Loans)
        {
            Console.WriteLine(
                $"{loan.Member.FirstName} - " +
                $"{loan.Book.Title} - " +
                $"{loan.LoanDate:yyyy-MM-dd}");
        }
    }

    private static Member? FindMember()
    {
        string email = Ask("Medlemmens e-post: ");

        return _library.Members.FirstOrDefault(m =>
            string.Equals(m.Email, email,
                StringComparison.OrdinalIgnoreCase));
    }

    private static Book? FindBook()
    {
        string isbn = Ask("ISBN: ");

        return _library.Books.FirstOrDefault(b =>
            b.ISBN == isbn);
    }

    private static string Ask(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    private static int AskInt(string prompt)
    {
        return int.TryParse(Ask(prompt), out int number)
            ? number : 0;
    }

    private static void Success(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}