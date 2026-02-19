using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace utazasCLI
{
    internal class Ajanlat
    {
        public string Tajegyseg {  get; set; }
        public int Ejszaka { get; set; }
        public string Honap {  get; set; }
        public int Foglalat { get; set; }
        public int Ar {  get; set; }

        public Ajanlat(string sor)
        {
            var tmp = sor.Split([' ',';'],StringSplitOptions.RemoveEmptyEntries);
            Tajegyseg  = tmp[0];
            Ejszaka = int.Parse(tmp[1]);
            Honap = tmp[2];
            Foglalat = int.Parse(tmp[3]);
            Ar = int.Parse(tmp[4]);
        }
    }
}