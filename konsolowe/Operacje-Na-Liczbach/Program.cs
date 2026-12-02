using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OperacjeNaTablicach operacjeNaTablicach = new OperacjeNaTablicach(50);

            operacjeNaTablicach.WyswietlTablice();

            int wartosc = 500;
            int szukaj = operacjeNaTablicach.WyszukajLiczbe(wartosc);

            if(szukaj != -1)
            {
                Console.WriteLine($"Znalezioną wartość dla {wartosc} jest pod indexem: {szukaj}");
            }

            int nieParzyste = operacjeNaTablicach.WyswietlNieparzysta();
            Console.WriteLine($"Liczb nieparzystych: {nieParzyste}");

            double sredniaElementow = operacjeNaTablicach.ObliczArytmetyczna();
            Console.WriteLine($"Średnia wszystkich elementów: {sredniaElementow}");

            Console.ReadKey();
        }
    }
}

