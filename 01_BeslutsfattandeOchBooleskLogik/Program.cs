using System.Diagnostics;

Console.WriteLine("Hello, World!");

if (Debugger.IsAttached)
{
    Console.Write("\n\nTryck på en tangent för att stänga fönstret...");
    Console.ReadKey();
}
