using System;
using System.Collections.Generic;
using System.Text;

namespace FoodTruckFesztival
{
    public class Kiallito
    {
        public string FurgonNev { get; set; }
        public string Kategoria { get; set; }
        public int FoglaltNapok { get; set; }
        public int AlapteruletNm { get; set; }
        public bool Aramigeny { get; set; }

        public Kiallito(string sor)
        {
            string[] darabol = sor.Split(";");
            FurgonNev = darabol[0];
            Kategoria = darabol[1];
            FoglaltNapok = int.Parse(darabol[2]);
            AlapteruletNm = int.Parse(darabol[3]);
            Aramigeny = bool.Parse(darabol[4]);
        }
        public double FizetendoOsszeg()
        {
            int teruletdij = AlapteruletNm * 1500 * FoglaltNapok;
            int aramcsatdij = 0;
            double kedvezmeny = 1;
            if (Aramigeny == true) { aramcsatdij = FoglaltNapok * 6000; }
            if (FoglaltNapok >= 4) { kedvezmeny = 0.9; }
            return (teruletdij+aramcsatdij)*kedvezmeny;
        }
        public override string ToString()
        {
            string Aram = "";
            if (Aramigeny == true) { Aram = "Árammal"; }
            else { Aram = "Áram nélkül"; }
            return $" {FurgonNev} ({Kategoria}): {FoglaltNapok} nap, {AlapteruletNm} nm [{Aram}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
