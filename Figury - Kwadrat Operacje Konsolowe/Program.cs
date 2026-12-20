using ConsoleApp2;

double bokkwadratu;
double bokA;
double bokB;

do
{
    Console.WriteLine("Podaj bok kwadratu");
    bokkwadratu = double.Parse(Console.ReadLine()!);
    if (bokkwadratu <=0) Console.WriteLine("Bok nie może być ujemny ani równy 0");

} while (bokkwadratu <= 0);

Kwadrat kwadrat = new Kwadrat(bokkwadratu);
Console.WriteLine($"Kwadrat o boku {kwadrat.GetBok()}");
Console.WriteLine($"  Pole: {kwadrat.Pole()}");
Console.WriteLine($"  Obwód: {kwadrat.Obwod()}");
Console.WriteLine();

Console.WriteLine("Podaj bok A prostokąta: ");
bokA = double.Parse(Console.ReadLine()!);
if (bokA <=0)
{
    Console.WriteLine("Bok nie może być ujemny ani równy 0.");
    return;
}

Console.WriteLine("Podaj bok B prostokąta: ");
bokB = double.Parse(Console.ReadLine()!);

if (bokB <= 0)
{
    Console.WriteLine("Bok nie może być ujemny ani równy 0.");
    return;
}

Prostokat prostokat = new Prostokat(bokA, bokB);
Console.WriteLine($"Prostokąt o bokach: {prostokat.GetBokA()} x {prostokat.GetBokB()}");
Console.WriteLine($"  Pole: {prostokat.Pole()}");
Console.WriteLine($"  Obwód: {prostokat.Obwod()}");
Console.WriteLine();

Figura f1 = kwadrat;
Figura f2 = prostokat;

Console.WriteLine($"Figura 1: {f1.Pole()} {f1.Obwod()}");
Console.WriteLine($"Figura 2: {f2.Pole()} {f2.Pole()}");