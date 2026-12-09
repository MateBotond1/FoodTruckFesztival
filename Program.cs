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
Console.WriteLine("\nÖsszesített statisztika:");
Console.WriteLine($"Fesztivál teljes bevétele: {Adatok.Sum(x=>x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legkisebb alapterület: {Adatok.Min(x => x.AlapteruletNm)} nm, legnagyobb alapterület: {Adatok.Max(x=>x.AlapteruletNm)} nm");
Console.WriteLine($"Átlagos alapterület: {(Adatok.Average(x=>x.AlapteruletNm)):F1} nm");
Kiallito legjobb = Adatok.MaxBy(x => x.FizetendoOsszeg());
Console.WriteLine($"Legtöbbet fizető kiállító: {legjobb.FurgonNev} ({legjobb.FizetendoOsszeg()} Ft)");
int aramigenyes = Adatok.Count(x => x.Aramigeny == true);
Console.WriteLine($"Áramigényes kiállítók száma: {aramigenyes} db");
Console.WriteLine("\nHAMBURGER kategóriájú kiállítók:");
List<Kiallito> hamburger = Adatok.Where(x => x.Kategoria == "HAMBURGER").ToList();
foreach(var sor in hamburger)
{
    Console.WriteLine($"{sor.FurgonNev} ({sor.FoglaltNapok} nap)");
}
Console.WriteLine("\nEldöntés:");
bool eldontes = Adatok.Any(x => x.FizetendoOsszeg() >= 140000);
if (eldontes == true) { Console.WriteLine("Volt 140 000 Ft feletti helypénz: Igen"); }
else { Console.WriteLine("Volt 140 000 Ft feletti helypénz: Nem"); }
Console.WriteLine("\nTop 3 legnagyobb alapterületű kiállító:");
List<Kiallito> top3=Adatok.OrderByDescending(x=>x.AlapteruletNm).Take(3).ToList();
for(int i = 0; i < top3.Count; i++)
{
    Console.WriteLine($"{i+1}. {top3[i].FurgonNev} - {top3[i].AlapteruletNm} nm");
}
