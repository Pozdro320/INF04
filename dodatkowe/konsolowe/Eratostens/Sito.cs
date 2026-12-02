using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eratostens
{
    internal class Sito
    {
        public bool[] tablica = new bool[101];

        public void WypelnijTablice()
        {
            for(int i = 2; i < tablica.Length; i++)
            {
                tablica[i] = true;
            }
        }

        public void Eratostens()
        {
            for(int i = 2; i < Math.Sqrt(100); i++)
            {
                if (tablica[i] == true) {
                    for(int j = 2 * i; j < tablica.Length; j += i)
                    {
                        tablica[j] = false;
                    }
                }
            }
        }
    }
}
