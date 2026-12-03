using ValidationLab.Core.Exercise4;
using System.Text.RegularExpressions;
using System.Text.Json;

namespace ValidationLab.App;

public class OrderRegistration
{
    public static void Run()
    {
        Console.WriteLine("\n--- Webbshopsorder ---");
        Console.WriteLine("1. Giltig order");
        Console.WriteLine("2. Ogiltig order - Kund och produkter");
        Console.WriteLine("3. Ogiltig order - Totalbelopp och dubbletter");
        Console.WriteLine("0. Tillbaka");

        Console.Write("Välj: ");
        string choice = Console.ReadLine() ?? "";

        string fileName;

        switch (choice)
        {
            case "1":
                fileName = "valid-order.json";
                break;

            case "2":
                fileName = "invalid-order-1.json";
                break;

            case "3":
                fileName = "invalid-order-2.json";
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Ogiltigt val.");
                return;
        }

        try
        {
            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "JsonData",
                fileName
            );

            string json = File.ReadAllText(filePath);

            Order? order = JsonSerializer.Deserialize<Order>(json);

            if (order == null)
            {
                Console.WriteLine("Ordern kunde inte läsas.");
                return;
            }

            var validator = new OrderValidator();
            var result = validator.Validate(order);

            if (result.IsValid)
            {
                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine("Ordern är giltig!");

                decimal total = order.Lines.Sum(
                    l => l.Quantity * l.UnitPrice
                );

                Console.WriteLine($"Totalbelopp: {total} kr");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;

                foreach (var error in result.Errors)
                {
                    var match = Regex.Match(
                        error.PropertyName,
                        @"^Lines\[(\d+)\]"
                    );

                    if (match.Success)
                    {
                        int rowNumber =
                            int.Parse(match.Groups[1].Value) + 1;

                        Console.WriteLine(
                            $"Rad {rowNumber}: {error.ErrorMessage}"
                        );
                    }
                    else
                    {
                        Console.WriteLine(error.ErrorMessage);
                    }
                }
            }
        }
        catch (IOException)
        {
            Console.WriteLine("JSON-filen kunde inte läsas.");
        }
        catch (JsonException)
        {
            Console.WriteLine("Ogiltigt JSON-format.");
        }
        finally
        {
            Console.ResetColor();
        }
    }
}