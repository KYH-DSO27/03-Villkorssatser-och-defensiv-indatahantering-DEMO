using System.Diagnostics;

Console.Write("Ange biljettklass (Economy / Business): ");
string? rawInput = Console.ReadLine();

// Fångar upp null, tom sträng ("") OCH enbart mellanslag ("   ")
if (string.IsNullOrWhiteSpace(rawInput))
{
    Console.WriteLine("Ogiltig inmatning: Fältet får inte vara tomt.");
    return;
}

string cleanInput = rawInput.Trim();

if (cleanInput.Equals("Business", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("Lounge-tillgång och fast track aktiverad.");
}
else if (cleanInput.Equals("Economy", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("Standardombordstigning aktiverad.");
}
else
{
    // Fail-Safe Default: Neka alltid okända värden!
    Console.WriteLine("Säkerhetsvarning: Okänd biljettklass. Åtkomst nekad.");
}


if (Debugger.IsAttached)
{
    Console.Write("\n\nTryck på en tangent för att stänga fönstret...");
    Console.ReadKey();
}
