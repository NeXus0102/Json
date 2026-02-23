using System.Text.Encodings.Web;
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
            string Fajl = File.ReadAllText("adatok.json", System.Text.Encoding.UTF8);
            Console.WriteLine(Fajl);
            Adat adat = JsonSerializer.Deserialize<Adat>(Fajl);
            foreach (var neve in adat.nevek)
            {
                Console.WriteLine(neve);
            }
            Console.WriteLine($"{adat.nevek[0]} életkora: {adat.korok[0]}");

            Fajl = File.ReadAllText("diakok.json", System.Text.Encoding.UTF8);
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

            string munkavallalokFajl = File.ReadAllText("Munkavallalok.json", System.Text.Encoding.UTF8);
            List<Munkavallalok> munkavallalok = JsonSerializer.Deserialize<List<Munkavallalok>>(munkavallalokFajl);

            Console.WriteLine("\nÚj munkavállaló:");
            Console.Write("Név: ");
            string name = Console.ReadLine();
            Console.Write("Fizetés: ");
            int fizetes = int.Parse(Console.ReadLine());
            Console.Write("Jogosítvány (true/false): ");
            bool jogositvany = bool.Parse(Console.ReadLine());
            Console.Write("Munkarend: ");
            string munkarend = Console.ReadLine();

            Munkavallalok uj = new Munkavallalok
            {
                nev = name,
                fizetes = fizetes,
                jogositvany = jogositvany,
                munkarend = munkarend
            };
            munkavallalok.Add(uj);

            Console.WriteLine("\nJogosítványosok:");
            foreach (var m in munkavallalok)
            {
                if (m.jogositvany == true)
                {
                    Console.WriteLine($"{m.nev} - {m.fizetes} - {m.munkarend}");
                }
            }

            string json = JsonSerializer.Serialize(munkavallalok, new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping});
            File.WriteAllText("munkavallalok.json", json, System.Text.Encoding.UTF8);


        }
    }
}
