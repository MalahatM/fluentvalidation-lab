using ValidationLab.Core.Exercise3;

namespace ValidationLab.App;

public class PersonnummerRegistration
{
    public static void Run()
    {
        var validator = new PersonValidator();

        while (true)
        {
            Console.WriteLine("\n--- Validera personnummer ---");

            Console.Write("Personnummer: ");

            var person = new Person
            {
                Pnr = Console.ReadLine() ?? ""
            };

            var result = validator.Validate(person);

            if (result.IsValid)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Giltigt personnummer!");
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
}