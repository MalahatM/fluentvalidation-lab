using ValidationLab.Core.Exercise2;

namespace ValidationLab.App;

public class AccountRegistration
{
    private static readonly HashSet<string> takenUsernames = new(
        StringComparer.OrdinalIgnoreCase)
    {
        "anna",
        "erik",
        "admin"
    };

    public static void Run()
    {
        var validator = new AccountValidator(takenUsernames);

        while (true)
        {
            Console.WriteLine("\n--- Skapa konto ---");

            var account = new Account
            {
                Username = Ask("Användarnamn: "),
                Password = AskPassword("Lösenord: "),
                ConfirmPassword = AskPassword("Bekräfta lösenord: ")
            };

            var result = validator.Validate(account);

            if (result.IsValid)
            {
                takenUsernames.Add(account.Username);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Kontot har skapats!");
                Console.ResetColor();
                break;
            }

            Console.ForegroundColor = ConsoleColor.Red;

            foreach (var error in result.Errors)
            {
                Console.WriteLine(error.ErrorMessage);
            }

            Console.ResetColor();
            Console.WriteLine("Försök igen.");
        }
    }

    private static string Ask(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    private static string AskPassword(string prompt)
    {
        Console.Write(prompt);

        string password = "";

        while (true)
        {
            var key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password = password[..^1];
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password += key.KeyChar;
                Console.Write("*");
            }
        }
    }
}