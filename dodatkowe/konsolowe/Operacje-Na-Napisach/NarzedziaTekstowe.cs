using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NarzedziaTekstowe
{
    internal class NarzedziaTekstowe
    {
        string samogloski = "aąeęiouóyAĄEĘIOUÓY";

        public int ZliczanieSamoglosek(string slowo)
        {
            if (string.IsNullOrEmpty(slowo)) return 0;

            int licznik = 0;

            for (int i = 0; i < slowo.Length; i++) {
                if (samogloski.IndexOf(slowo[i]) != -1){
                    licznik++;
                }
            }

            return licznik;
        }

        public string Powtorzenia(string slowo)
        {
            if (string.IsNullOrEmpty(slowo)) return "";

            string wynik = slowo[0].ToString();

            for (int i = 1; i < slowo.Length; i++)
            {
                if (slowo[i] != slowo[i - 1])
                {
                    wynik += slowo[i];
                }

            }

            return wynik;
        }


    }
}
