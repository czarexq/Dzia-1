using System;

namespace ConsoleApp5
{
    public class Program
    {
        static void Main()
        {
            Console.WriteLine("TEST KLASY LICZBA");
            Liczba moja_liczba = new Liczba();
            moja_liczba.pierwsza_liczba = 5;
            moja_liczba.PokazLiczbe();

            moja_liczba.ZmienLiczbe(10);
            moja_liczba.PokazLiczbe();

            Console.WriteLine("\nTEST KLASY DWIE LICZBY");
            DwieLiczby moje_liczby = new DwieLiczby();
            moje_liczby.pierwsza_liczba = 15;
            moje_liczby.druga_liczba = 20;

            moje_liczby.Suma();
            moje_liczby.Srednia();

            moje_liczby.ZmienLiczby(30, 45);
            moje_liczby.Suma();

            moje_liczby.PokazLiczby();
        }
    }
}