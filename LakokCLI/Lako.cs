using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LakokCLI
{
    public class Lako
    {
        public string Cim { get; private set; }
        public int LakokSzama { get; private set; }
        public string Tulaj { get; private set; }
        public int LakasMeret { get; private set; }
        public int Tartozas { get;  set; }


        public Lako(string cim, int lakokSzama, string tulaj, int lakasMeret, int tartozas)
        {
            Cim = cim;
            LakokSzama = lakokSzama;
            Tulaj = tulaj;
            LakasMeret = lakasMeret;
            Tartozas = tartozas;
        }

        public Lako(string sor)
        {
            string[] adatok = sor.Split(',');
            Cim = adatok[0] + adatok[1];
            LakokSzama = int.Parse(adatok[2]);
            Tulaj = adatok[3];
            LakasMeret = int.Parse(adatok[4]);
            Tartozas = int.Parse(adatok[5]);
        }

        public bool Tartozik()
        {
            return Tartozas > 0;
        }

        public bool Tulzsufolt()
        {
            return ((LakasMeret - 40) / 4) < LakokSzama;
        }
    }
}
