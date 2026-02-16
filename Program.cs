using System.Text.Json;

namespace ConsoleApp4
{
    class Adat
    {
        public List<string> nevek { get; set; }
        public List<int> korok { get; set; }
    }

    class Diak
    {
        public string nev { get; set; }
        public List<int> jegyek { get; set; }
    }

    class Munkavallalok
    {
        public string nev { get; set; }
        public int fizetes { get; set; }
        public bool jogositvany { get; set; }
        public string munkarend { get; set; }
    }

    internal class Program
    {

        static void Main(string[] args)
        {
            string Fajl = File.ReadAllText("adatok.json", System.Text.Encoding.Latin1);
            Console.WriteLine(Fajl);
            Adat adat = JsonSerializer.Deserialize<Adat>(Fajl);
            foreach (var neve in adat.nevek)
            {
                Console.WriteLine(neve);
            }
            //első életkor kiírása
            Console.WriteLine($"{adat.nevek[0]} életkora: {adat.korok[0]}");

            //masodik feladat
            Fajl = File.ReadAllText("diakok.json", System.Text.Encoding.Latin1);
            Console.WriteLine(Fajl);
            List<Diak> diakok = JsonSerializer.Deserialize<List<Diak>>(Fajl);
            Console.WriteLine("Keresett név: ");
            String nev = Console.ReadLine();
            bool megvan = false;
            foreach (var diak in diakok)
            {
                if (diak.nev == nev)
                {
                    Console.WriteLine($"Átlaga:" + diak.jegyek.Average());
                    megvan = true;
                }
            }
            if(megvan == false)
            {
                Console.WriteLine("Ilyen nevű diák nincsen");
            }

            //harmadik feladat
            Fajl = File.ReadAllText("munkavallalok.json", System.Text.Encoding.Latin1);
            Console.WriteLine(Fajl);
            List<Munkavallalok> munkavallalok = JsonSerializer.Deserialize<List<Munkavallalok>>(Fajl);
            Console.WriteLine("");


        }
    }
}
