using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace uzenetrogzito
{
    internal class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 - Üzenet felvitele");
                Console.WriteLine("2 - Üzenetek megtekintése");
                Console.WriteLine("0 - Kilépés");
                Console.Write("Válassz: ");

                string valasztas = Console.ReadLine();

                if (valasztas == "1")
                    uzenetfelvitel();
                else if (valasztas == "2")
                    uzenetmegtekintes();
                else if (valasztas == "0")
                    break;
            }
        }

        static void uzenetfelvitel()
        {
            Console.Clear();
            Console.WriteLine("Válassz részleget:");
            Console.WriteLine("11 - titkárság");
            Console.WriteLine("14 - tanári");
            Console.WriteLine("15 - kollégium");
            Console.WriteLine("16 - könyvtár");
            Console.Write("Részleg: ");
            string reszleg = Console.ReadLine();

            if (reszleg != "11" && reszleg != "14" && reszleg != "15" && reszleg != "16")
            {
                Console.WriteLine("Hibás mellék szám!");
                Console.ReadKey();
                return;
            }

            Console.Write("Neved: ");
            string nev = Console.ReadLine();

            Console.Write("Üzenet: ");
            string uzenet = Console.ReadLine();

            string telefon = telefonszamgeneralas();
            string ido = DateTime.Now.ToString("yyyy. MM. dd. H:mm:ss");
            int sorszam = kovetkezosorszam(reszleg);

            string sor = $"{sorszam};{nev};{uzenet};{telefon};{ido}";
            File.AppendAllText($"{reszleg}.txt", sor + Environment.NewLine);

            Console.WriteLine("Üzenet mentve!");
            Console.ReadKey();
        }

        static void uzenetmegtekintes()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("11 - titkárság");
                Console.WriteLine("14 - tanári");
                Console.WriteLine("15 - kollégium");
                Console.WriteLine("16 - könyvtár");
                Console.WriteLine(" 1 - összes");
                Console.WriteLine(" 0 - vissza");
                Console.Write("Válassz: ");

                string valasztas = Console.ReadLine();

                if (valasztas == "0") break;

                if (valasztas == "1")
                    osszesuzenet();
                else if (valasztas == "11" || valasztas == "14" || valasztas == "15" || valasztas == "16")
                    reszleguzenetek(valasztas);
            }
        }

        static void reszleguzenetek(string reszleg)
        {
            Console.Clear();
            string fajl = $"{reszleg}.txt";

            if (!File.Exists(fajl))
            {
                Console.WriteLine("Nincsenek üzenetek.");
            }
            else
            {
                Console.WriteLine($"{reszleg}. MELLÉK ÜZENETEI");
                string[] uzenetek = File.ReadAllLines(fajl);

                foreach (string uzenet in uzenetek)
                {
                    Console.WriteLine(uzenet);
                }

                Console.Write("\nTöröljem az üzeneteket? (i/n): ");
                if (Console.ReadLine().ToLower() == "i")
                {
                    File.Delete(fajl);
                    Console.WriteLine("Törölve!");
                }
            }

            Console.ReadKey();
        }

        static void osszesuzenet()
        {
            Console.Clear();

            string[] reszlegek = { "11", "14", "15", "16" };
            bool vanuzenet = false;

            foreach (string reszleg in reszlegek)
            {
                string fajl = $"{reszleg}.txt";

                if (File.Exists(fajl) && new FileInfo(fajl).Length > 0)
                {
                    vanuzenet = true;
                    Console.WriteLine($"\n--- {reszleg}. Részleg ---");
                    string[] uzenetek = File.ReadAllLines(fajl);

                    foreach (string uzenet in uzenetek)
                    {
                        Console.WriteLine(uzenet);
                    }
                }
            }

            if (!vanuzenet)
            {
                Console.WriteLine("Nincsenek üzenetek.");
            }
            else
            {
                Console.Write("\nTöröljem az összes üzenetet? (i/n): ");
                if (Console.ReadLine().ToLower() == "i")
                {
                    foreach (string reszleg in reszlegek)
                    {
                        if (File.Exists($"{reszleg}.txt"))
                            File.Delete($"{reszleg}.txt");
                    }
                    Console.WriteLine("Összes üzenet törölve!");
                }
            }

            Console.ReadKey();
        }

        static string telefonszamgeneralas()
        {
            Random rnd = new Random();
            string szam = "+36";

            for (int i = 0; i < 8; i++)
            {
                szam += rnd.Next(0, 10);
            }

            return szam;
        }

        static int kovetkezosorszam(string reszleg)
        {
            string fajl = $"{reszleg}.txt";

            if (!File.Exists(fajl)) return 1;

            string[] sorok = File.ReadAllLines(fajl);
            if (sorok.Length == 0) return 1;

            string utolso = sorok[sorok.Length - 1];
            string[] reszek = utolso.Split(';');

            if (int.TryParse(reszek[0], out int sorszam))
                return sorszam + 1;

            return 1;
        }
    }
}
