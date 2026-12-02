using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NarzedziaTekstowe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NarzedziaTekstowe narzedziaTekstowe = new NarzedziaTekstowe();

            Console.WriteLine("Podaj tekst:");

            string tekst = Console.ReadLine();

            int liczbaSamoglosek = narzedziaTekstowe.ZliczanieSamoglosek(tekst);
            string powtorzenia = narzedziaTekstowe.Powtorzenia(tekst);

            Console.Write($"Liczba polskich zanków: {liczbaSamoglosek}");
            Console.Write($"\nPo usunięciu powtórzeń: {powtorzenia}");

            Console.ReadKey();
        }
    }
}
