
// zaprojektuj klase do przechowywania jednej liczby calkowitej 
// metody: 
//      zmien liczbe
//      pokaz liczbe

// utworz klase podobna o nazwie dwie liczby
// ktora dziedziczy z klasy liczby i sluzy do przechowywania dwoch liczb calkowitych

// metody:
//      pokaz liczby
//      suma liczb
//      srednia liczb
//      zmiana liczb

// po wpisaniu 1 jako parametr zwraca wartosc 1 liczby po wpisaniu 2 zwraca wartosc 2 liczby


using Zadanie;

dwieliczby dwieliczby = new dwieliczby(1, 5);

Console.WriteLine($"liczba 1: {dwieliczby.pokazliczbe(1)}");

Console.WriteLine($"liczba 2: {dwieliczby.pokazliczbe(2)}");


Console.WriteLine($"Srednia liczb: {dwieliczby.srednialiczb()}");

Console.WriteLine($"Suma liczb: {dwieliczby.sumaliczb()}");

dwieliczby.zmienliczbe(1, 10);
dwieliczby.zmienliczbe(2, 5);

Console.WriteLine($"liczba 1: {dwieliczby.pokazliczbe(1)}");

Console.WriteLine($"liczba 2: {dwieliczby.pokazliczbe(2)}");


Console.WriteLine($"Srednia liczb: {dwieliczby.srednialiczb()}");

Console.WriteLine($"Suma liczb: {dwieliczby.sumaliczb()}");
