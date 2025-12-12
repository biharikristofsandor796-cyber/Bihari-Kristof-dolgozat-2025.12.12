using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakoelat_BihariKristof
{
    class Auto
    {
        public Auto(string marka, string tipus, int gyartev, int fogyasztas, int megtetkilometr)
        {
            Marka = marka;
            this.tipus = tipus;
            this.gyartev = gyartev;
            this.fogyasztas = fogyasztas;
            this.megtetkilometr = megtetkilometr;
        }

        public string Marka { get; set; }
        public string tipus { get; set; }
        public int gyartev { get; set; }
        public int fogyasztas { get; set; }
        public int megtetkilometr { get; set; }

        public int eletkor()
        {
            return DateTime.Now.Year - gyartev;
        }
        public double fogyaszt()
        {
            return (double)fogyasztas / megtetkilometr;
        }
        public double atlagfogyasztas_kmre()
        {
            return (double)megtetkilometr / 100 * fogyasztas;
        }

        public void adatkiiras()

        {
            Console.WriteLine($"marka: {Marka}");
            Console.WriteLine($"Tipuss: {tipus}");
            Console.WriteLine($"gyartás : {gyartev  }");
            Console.WriteLine($"eletkor: {eletkor}");
            Console.WriteLine($"fogyasztás: {fogyaszt}");
            Console.WriteLine($"megtetkilométer: {megtetkilometr}");
            Console.WriteLine($"oszesfellhasznlát: {fogyaszt}");
            Console.WriteLine($"átlag: {atlagfogyasztas_kmre}");

        }

    }
