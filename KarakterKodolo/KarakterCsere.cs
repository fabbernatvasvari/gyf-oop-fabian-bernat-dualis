using System;

namespace KarakterKodolo
{
    public class KarakterCsere
    {
        public string Tarolt { get; set; }

        public KarakterCsere(string s)
        {
            Tarolt = s;
        }

        public string Csere()
        {
            var r = "";
            foreach (var c in Tarolt)
            {
                if (char.IsLetter(c)) r += "?";
                else if (char.IsDigit(c)) r += "*";
                else r += c;
            }
            return r;
        }
    }
}