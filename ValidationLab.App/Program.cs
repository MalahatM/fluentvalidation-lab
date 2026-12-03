using ValidationLab.App;

while (true)
{
    Console.WriteLine("\n--- Validation Lab ---");
    Console.WriteLine("1. Medlemsregistrering");
    Console.WriteLine("2. Skapa konto");
    Console.WriteLine("3. Validera personnummer");
	Console.WriteLine("4. Webbshopsorder");
	Console.WriteLine("5. Bibliotekssystem");
    Console.WriteLine("0. Avsluta");

    Console.Write("Välj övning: ");

    switch (Console.ReadLine())
    {
        case "1":
            MemberRegistration.Run();
            break;

        case "2":
            AccountRegistration.Run();
            break;

        case "3":
            PersonnummerRegistration.Run();
            break;

		case "4":
        OrderRegistration.Run();
            break;

        case "5":
            LibraryRegistration.Run();
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Ogiltigt val.");
            break;
    }
}