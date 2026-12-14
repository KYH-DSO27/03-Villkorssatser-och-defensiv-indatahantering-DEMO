using System.Diagnostics;

double vehicleLength = 4.85;
const double MaxStandardLength = 5.00;

if (vehicleLength <= MaxStandardLength)
{
    Console.WriteLine("Välkommen till personbilsdäck A!");
}
else
{
    Console.WriteLine("Fordonet kräver bokning på lastbilsdäck.");
}

string? promoCode = null;

// SÄKERT: Om promoCode är null körs ALDRIG .Length!
if (promoCode != null && promoCode.Length == 6)
{
    Console.WriteLine("Giltigt format på rabattkod!");
}
else
{
    Console.WriteLine("Ogiltig eller saknad rabattkod.");
}

int age = 34;
decimal ticketPrice;

if (age < 7)
{
    ticketPrice = 0m; // Barn reser gratis
}
else if (age < 18)
{
    ticketPrice = 145m; // Ungdomsbiljett
}
else if (age >= 65)
{
    ticketPrice = 195m; // Seniorbiljett
}
else
{
    ticketPrice = 290m; // Ordinarie vuxenbiljett
}

Console.WriteLine($"Biljettpris: {ticketPrice:C}");

Console.Write("Ange antal passagerare (1-9): ");

if (!int.TryParse(Console.ReadLine(), out int count))
{
    Console.WriteLine("Fel: Du måste ange ett heltal.");
    return;
}

if (count < 1 || count > 9)
{
    Console.WriteLine("Fel: Antal måste vara mellan 1 och 9.");
    return;
}

// Här nere vet vi med 100 % säkerhet att count är giltigt!
Console.WriteLine($"Bokning skapad för {count} passagerare.");

if (Debugger.IsAttached)
{
    Console.Write("\n\nTryck på en tangent för att stänga fönstret...");
    Console.ReadKey();
}
