using ValidationLab.Core.Exercise1;
using FluentValidation;

namespace ValidationLab.App;

public class MemberRegistration
{
    public static void Run()
    {
        var validator = new MemberValidator();
        var member = new Member();

        Console.WriteLine("\n--- Medlemsregistrering ---");

        ValidateField(nameof(Member.FirstName),
            () => member.FirstName = Ask("Förnamn: "));

        ValidateField(nameof(Member.LastName),
            () => member.LastName = Ask("Efternamn: "));

        ValidateField(nameof(Member.Email),
            () => member.Email = Ask("E-post: "));

        ValidateField(nameof(Member.PhoneNumber),
            () => member.PhoneNumber = Ask("Telefonnummer: "));

        ValidateField(nameof(Member.PostalCode),
            () => member.PostalCode = Ask("Postnummer: "));

        Console.WriteLine("\n1. Bas");
        Console.WriteLine("2. Premium");
        Console.WriteLine("3. Student");

        ValidateField(nameof(Member.MembershipType), () =>
        {
            member.MembershipType =
                int.TryParse(Ask("Ditt val: "), out var choice)
                    ? (MembershipType)choice
                    : (MembershipType)0;
        });

        ValidateField(nameof(Member.Age), () =>
        {
            member.Age =
                int.TryParse(Ask("Ålder: "), out var age)
                    ? age : 0;
        });

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Välkommen, {member.FirstName}!");
        Console.ResetColor();

        void ValidateField(string propertyName, Action readInput)
        {
            while (true)
            {
                readInput();

                var result = validator.Validate(member,
                    options => options.IncludeProperties(propertyName));

                if (result.IsValid)
                    break;

                Console.ForegroundColor = ConsoleColor.Red;

                foreach (var error in result.Errors)
                {
                    Console.WriteLine(error.ErrorMessage);
                }

                Console.ResetColor();
            }
        }
    }

    private static string Ask(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }
}