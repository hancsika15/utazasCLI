using System.Text;
using System.IO;
using utazasCLI;
internal class Program
{
    private static void Main(string[] args)
    {
        const string TxtPath = "..\\..\\..\\SRC\\utazas.txt";
        const string F5Path = "..\\..\\..\\SRC\\feladat_5.txt";

        List<Ajanlat> ajanlatok = [];
        string[] nyar = ["Június", "Július", "Augusztus"];
        string[] tel = ["December", "Január", "Február"];

        using StreamReader sr = new StreamReader(TxtPath);
        while (!sr.EndOfStream) ajanlatok.Add(new(sr.ReadLine()));


        //Console.WriteLine(ajanlatok.Count());

        Feladat2(ajanlatok, nyar);
        Feladat3(ajanlatok);
        Feladat4(ajanlatok);
        Feladat5(F5Path, ajanlatok);
        Feladat6(ajanlatok, tel);
        Feladat7(ajanlatok);
        Feladat8(ajanlatok);
        Feladat9(ajanlatok);

    }

    private static void Feladat9(List<Ajanlat> ajanlatok)
    {
        var f9 = ajanlatok.Any(a => a.Foglalat > 30);
        Console.WriteLine($"{(f9 ? "Van" : "Nincs")} olyan ut amire 30-nál többen jelentkeztek.");
    }

    private static void Feladat8(List<Ajanlat> ajanlatok)
    {
        var f8 = ajanlatok.Min(a => a.Ar);
        Console.WriteLine($"A legolcsóbb utazás: {f8} HUF");
    }

    private static void Feladat7(List<Ajanlat> ajanlatok)
    {
        var f7 = ajanlatok
                    .Where(a => a.Tajegyseg == "Bakony")
                    .Average(a => a.Ejszaka);
        Console.WriteLine($"Átlagosan {f7} éjszakát töltöttek az utazók a Bakonyban.");
    }

    private static void Feladat6(List<Ajanlat> ajanlatok, string[] tel)
    {
        var f6 = ajanlatok
                    .Where(a => tel.Contains(a.Honap) && (a.Tajegyseg == "Mátra" || a.Tajegyseg == "Bükk"))
                    .Sum(a => a.Foglalat);

        Console.WriteLine($"A téli Mátra és Bükk utazások: {f6} fő");
    }

    private static void Feladat5(string F5Path, List<Ajanlat> ajanlatok)
    {
        var f5 = ajanlatok
                    .Where(a => a.Ejszaka >= 3 && a.Foglalat <= 20 && a.Foglalat >= 10);
        using StreamWriter sw = new(F5Path, false, Encoding.UTF8);
        foreach (var e in f5)
        {
            sw.WriteLine($"{e.Tajegyseg},{e.Ejszaka}");
        }
        Console.WriteLine("Kiírás megtörtént");
    }

    private static void Feladat4(List<Ajanlat> ajanlatok)
    {
        var f4 = ajanlatok
                    .Where(a => a.Honap == "Január")
                    .Sum(a => a.Ar);

        Console.WriteLine($"A cégjanuári bevétele: {f4} HUF");
    }

    private static void Feladat3(List<Ajanlat> ajanlatok)
    {
        var f3 = ajanlatok
                    .Where(a => a.Tajegyseg == "Tisza-tó")
                    .Sum(a => a.Ejszaka);

        Console.WriteLine($"A Tisza-tó éjszakák száma: {f3}");
    }

    private static void Feladat2(List<Ajanlat> ajanlatok, string[] nyar)
    {
        var f2 = ajanlatok
                    .Where(a => nyar.Contains(a.Honap) && a.Tajegyseg == "Balaton")
                    .Select(a => new { a.Honap, a.Ar });

        Console.WriteLine("A Balaton nyári utak:");
        foreach (var b in f2)
        {
            Console.WriteLine($"\t{b.Honap,-10} - {b.Ar,6} HUF");
        }
    }
}