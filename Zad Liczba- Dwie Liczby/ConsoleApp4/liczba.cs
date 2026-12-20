using System;

namespace ConsoleApp5
{
    public class Liczba
    {
        public int pierwsza_liczba;

        public void PokazLiczbe()
        {
            Console.WriteLine("Liczba wynosi: " + pierwsza_liczba);
        }

        public void ZmienLiczbe(int nowaLiczba)
        {
            pierwsza_liczba = nowaLiczba;
        }
    }
}