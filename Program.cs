using FoodTruckFesztival;
List<Kiallito> Adatok=new List<Kiallito>();
Console.WriteLine("Rögzített kiállítók:");
foreach(string sor in File.ReadAllLines("kiallitok.txt").Skip(1))
{
    Adatok.Add(new Kiallito(sor));
}
foreach(Kiallito aktualis in Adatok)
{
    Console.WriteLine(aktualis);
}
Console.WriteLine("Összesített statisztika:");
Console.WriteLine($"Fesztivál teljes bevétele: {Adatok.Sum(x=>x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legkisebb alapterület: {Adatok.Min(x => x.AlapteruletNm)} nm, legnagyobb alapterület: {Adatok.Max(x=>x.AlapteruletNm)} nm");
Console.WriteLine($"Átlagos alapterület: {Adatok.Average(x=>x.AlapteruletNm)} nm");
Kiallito legjobb = Adatok.MaxBy(x => x.FizetendoOsszeg());
Console.WriteLine($"Legtöbbet fizető kiállító: {legjobb.FurgonNev} ({legjobb.FizetendoOsszeg()} Ft)");

