using System;

namespace Macska
{
    public class Macska
    {
        public string Nev { get; set; }
        public double Suly { get; set; }
        public bool Ehes { get; set; }

        public Macska(string nev, double suly, bool ehes)
        {
            Nev = nev;
            Suly = suly;
            Ehes = ehes;
        }

        public Macska(string nev, double suly)
        {
            Nev = nev;
            Suly = suly;
            Ehes = true;
        }

        public bool Eszik(double etel)
        {
            if (!Ehes) return false;
            Suly += etel;
            Ehes = false;
            return true;
        }

        public void Futkos()
        {
            Suly -= 0.1;
            if (!Ehes) Ehes = true;
        }

        public override string ToString() => $"{Nev}, {Suly}, {Ehes}";
    }
}