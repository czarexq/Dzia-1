using ConsoleApp2;


Kwadrat kwadrat = new Kwadrat(7);
Prostokat prostokat = new Prostokat(7, 6);
Okrag okrag = new Okrag(6);

Console.WriteLine($"Kwadrat o boku {kwadrat.GetBok()}");
Console.WriteLine($"Pole: {kwadrat.Pole()}");
Console.WriteLine($"Obwod: {kwadrat.Obwod()}");

Console.WriteLine($"Okrag o promieniu: {okrag.getPromien()}");
Console.WriteLine($"Obwod: {okrag.Obwod()}");
Console.WriteLine($"Pole: {okrag.Pole()}");

Figura f1 = new Kwadrat(6);
Figura f2 = new Prostokat(6, 7);

Console.WriteLine($"Figura 1: {f1.Pole()} {f1.Obwod()}");
Console.WriteLine($"Figura 2: {f2.Pole()} {f2.Pole()}");