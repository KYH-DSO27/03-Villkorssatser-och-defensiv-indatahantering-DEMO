using System.Diagnostics;

string routeCode = "GOT-KIE";

switch (routeCode)
{
    case "GOT-FRH":
        Console.WriteLine("Avgång från Majnabbeterminalen, Göteborg.");
        break;
    case "GOT-KIE":
        Console.WriteLine("Avgång från Tysklandsterminalen, Göteborg.");
        break;
    default:
        Console.WriteLine("Okänd ruttkod. Kontakta kundservice.");
        break;
}

string port = "Frederikshavn";

switch (port)
{
    case "Frederikshavn":
    case "Grenaa":
    case "Kiel":
        Console.WriteLine("EU-hamn: Ingen tullklarering krävs.");
        break;
    case "Oslo":
        Console.WriteLine("Norge (utanför EU): Tullregler gäller!");
        break;
    default:
        Console.WriteLine("Okänd destination.");
        break;
}

string cabinClass = "Deluxe";

decimal cabinPrice = cabinClass switch
{
    "Economy" => 450m,
    "Standard" => 750m,
    "Deluxe" => 1290m,
    "Suite" => 2400m,
    _ => 0m // Discard (_) motsvarar default
};

Console.WriteLine($"Hyttklass {cabinClass}: {cabinPrice:C}");

int windSpeedMs = 22;

string weatherStatus = windSpeedMs switch
{
    < 0 => "Ogiltigt mätvärde",
    >= 0 and < 8 => "Lugnt väder – normal överfart",
    >= 8 and < 18 => "Frisk vind – viss sjögång",
    >= 18 and < 25 => "Kuling – säkra last på bildäck!",
    >= 25 => "Stormvarning – avgång inställd!"
};
Console.WriteLine(weatherStatus);



if (Debugger.IsAttached)
{
    Console.Write("\n\nTryck på en tangent för att stänga fönstret...");
    Console.ReadKey();
}
