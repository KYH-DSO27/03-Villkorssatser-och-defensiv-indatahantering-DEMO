using System.Diagnostics;

bool hasPriorityBoarding = false;

string boardingLane = hasPriorityBoarding ? "Fil 1 (VIP)" : "Fil 2 (Standard)";
decimal surcharge = hasPriorityBoarding ? 120m : 0m;

Console.WriteLine($"Kör till {boardingLane}. Tillägg: {surcharge:C}");

// string? betyder att variabeln är nullbar (får lov att vara null)
string? selectedPort = null;

// 1. Null-coalescing (??): Läser värdet, men ger ett reservvärde om det är null
// (selectedPort är fortfarande null efter denna rad!)
string departurePort = selectedPort ?? "Göteborg";
Console.WriteLine($"Avgångshamn: {departurePort}");

// 2. Null-coalescing assignment (??=): Tilldelar reservvärdet till variabeln
// om den är null – annars behålls det befintliga värdet
//selectedPort = "Kiel";
selectedPort ??= "Frederikshavn";
Console.WriteLine($"Sparad hamn: {selectedPort}");

const double MaxAllowedWeightKg = 3500.0;

Console.Write("Ange fordonets vikt i kg: ");

if (!double.TryParse(Console.ReadLine(), out double weightKg))
{
    Console.WriteLine("Ogiltig inmatning: Ange ett numeriskt värde.");
    return;
}

if (weightKg <= 0)
{
    Console.WriteLine("Ogiltig vikt: Fordonet måste väga mer än 0 kg.");
    return;
}

string status = weightKg <= MaxAllowedWeightKg
    ? "Godkänd för personbilsdäck."
    : "För tungt! Måste bokas som tung transport.";

Console.WriteLine(status);

if (Debugger.IsAttached)
{
    Console.Write("\n\nTryck på en tangent för att stänga fönstret...");
    Console.ReadKey();
}
