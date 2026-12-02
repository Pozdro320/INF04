using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class OperacjeNaTablicach
    {
        private int[] tablica;
        private int liczbaElementow;

        public OperacjeNaTablicach(int rozmiar)
        {
            liczbaElementow = rozmiar;

            tablica = new int[rozmiar];

            Random losuj = new Random();

            for(int i = 0; i < liczbaElementow; i++)
            {
                tablica[i] = losuj.Next(1, 1001);
            }
        }

        public void WyswietlTablice()
        {
            for (int i = 0; i < liczbaElementow; i++) 
            {
                Console.WriteLine($"{i}: {tablica[i]}");
            }

        }

        public int WyszukajLiczbe(int szukana)
        {
            for(int i = 0; i < liczbaElementow; i++)
            {
                if (tablica[i] == szukana)
                {
                    return i;
                }

            }

            return -1;

        }

        public int WyswietlNieparzysta()
        {
            int licznikNieParzystych = 0;
            Console.WriteLine("Liczby nieparzyste:");
            for (int i = 0; i < liczbaElementow; i++)
            {
                if (tablica[i] % 2 != 0)
                {
                    Console.WriteLine(tablica[i]);
                    licznikNieParzystych++;
                }
            }
            return licznikNieParzystych;
        }

        public double ObliczArytmetyczna()
        {

            int sumaTablicy = 0;

            for (int i = 0; i < liczbaElementow; i++)
            {
                sumaTablicy += tablica[i];
            }

            return (double)sumaTablicy / liczbaElementow;
        }
    }
}
