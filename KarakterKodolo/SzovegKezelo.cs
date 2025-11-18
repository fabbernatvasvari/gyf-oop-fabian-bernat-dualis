using System;

namespace KarakterKodolo
{
	public class SzovegKezelo
	{
		public string Szoveg { get; set; }

		public SzovegKezelo(string szoveg)
		{
			Szoveg = szoveg;
		}

		public string Nagybetus() => Szoveg.ToUpper();
		public string Kisbetus() => Szoveg.ToLower();
		public bool Tartalmaz(string resz) => Szoveg.Contains(resz);
		public int Elfordulas(string resz)
		{
			int c = 0, i = 0;
			while ((i = Szoveg.IndexOf(resz, i)) != -1) { c++; i += resz.Length; }
			return c;
		}
	}
}