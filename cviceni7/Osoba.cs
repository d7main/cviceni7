using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cviceni7
{
    internal class Osoba
    {
        private string jmeno;
        private double Mzda;

       public Osoba() { }
        public string Jmeno { get; set; }

        public double mzda { get; set; }
        public string Typ { get; set; }
        public DateTime DatumPridani { get; set; }

}
}
