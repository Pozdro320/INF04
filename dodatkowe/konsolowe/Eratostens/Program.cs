using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eratostens
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Sito sito = new Sito();

            sito.WypelnijTablice();

            sito.Eratostens();

            bool przecinek = true;

            for(int i = 2; i < sito.tablica.Length; i++)
            {
                if (sito.tablica[i] == true)
                {
                    if (!przecinek)
                    {
                        Console.Write(", ");
                    }
                    Console.Write(i);
                    przecinek = false;
                }
            }

            Console.ReadKey();
        }
    }
}
