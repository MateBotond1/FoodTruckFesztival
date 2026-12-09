using FoodTruckFesztival;
List<Kiallito> Adatok=new List<Kiallito>();
foreach(string sor in File.ReadAllLines("kiallitok.txt").Skip(1))
{
    Adatok.Add(new Kiallito(sor));
}

