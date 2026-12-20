using System;

namespace ConsoleApp5
{
    public class DwieLiczby : Liczba
    {
        public int druga_liczba;

        public void ZmienLiczby(int nowaPierwsza, int nowaDruga)
        {
            pierwsza_liczba = nowaPierwsza;
            druga_liczba = nowaDruga;
        }

        public void Suma()
        {
            Console.WriteLine("Suma to: " + (pierwsza_liczba + druga_liczba));
        }

        public void Srednia()
        {
            double srednia = (pierwsza_liczba + druga_liczba) / 2.0;
            Console.WriteLine("Średnia to: " + srednia);
        }

        public void PokazLiczby()
        {
            Console.Write("Napisz 1, aby wypisać pierwszą liczbę, albo 2 aby wypisać drugą liczbę: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("Pierwsza liczba: " + pierwsza_liczba);
            }
            else if (choice == 2)
            {
                Console.WriteLine("Druga liczba: " + druga_liczba);
            }
            else
            {
                Console.WriteLine("Niepoprawny wybór!");
            }
        }
    }
}