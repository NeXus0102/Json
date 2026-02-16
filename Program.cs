using System.Text.Json;

namespace ConsoleApp4
{
    class Adat
    {
        public List<string> nevek { get; set; }
        public List<int> korok { get; set; }
    }

    internal class Program
    {

        static void Main(string[] args)
        {
            string Fajl = File.ReadAllText("adatok.json", System.Text.Encoding.Latin1);
            Console.WriteLine(Fajl);
            Adat adat = JsonSerializer.Deserialize<Adat>(Fajl);
            foreach (var nev in adat.nevek)
            {
                Console.WriteLine(nev);
            }
            //első életkor kiírása
            Console.WriteLine($"{adat.nevek[0]} életkora: {adat.korok[0]}");

            //masodik feladat

        }
    }
}
