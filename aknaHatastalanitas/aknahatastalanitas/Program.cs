using System.Data;

namespace aknahatastalanitas
{
    internal class Program
    {
        static int talalatok = 0;
        static bool mapOn = true;
        static int lovesSzam = 0;
        static List<string> iranyok = new List<string>();

        static void PalyaRajzolas(char[,] palya, int palyaSorok, int palyaOszlopok, int aknaszam)
        {
            int nagyobbitas;
            Console.Clear();
            Console.Write("--- Akna hatástalanító játék ---");

            if (palyaOszlopok > 40) nagyobbitas = 2;
            else nagyobbitas = 30;

            Console.SetCursorPosition(palyaOszlopok + nagyobbitas, 0);
            Console.WriteLine($"Eltalált aknák száma: {talalatok}".PadRight(10));
            Console.SetCursorPosition(palyaOszlopok + nagyobbitas, 1);
            Console.WriteLine($"Maradt aknák: {aknaszam - talalatok}".PadRight(10));
            Console.SetCursorPosition(palyaOszlopok + nagyobbitas, 2);
            Console.WriteLine($"Lövések száma: {lovesSzam}".PadRight(10));
            if (iranyok.Count > 0)
            {
                Console.SetCursorPosition(palyaOszlopok + nagyobbitas, 4);
                Console.WriteLine("A lövésed ennek a szomszédjában van még akna: ");
                int i = 0;
                foreach (string irany in iranyok)
                {
                    Console.SetCursorPosition(palyaOszlopok + nagyobbitas, i + 5);
                    Console.Write(irany);
                    i++;
                }
            }
            Console.SetCursorPosition(0, 1);
            for (int idxSor = 0; idxSor <= palyaSorok - 1; idxSor++)
            {
                for (int idxOszlop = 0; idxOszlop <= palyaOszlopok - 1; idxOszlop++)
                {
                    if (palya[idxSor, idxOszlop] == '#')
                    {
                        Console.Write('.');
                    }
                    else
                    {
                    Console.Write(palya[idxSor, idxOszlop]);
                    }
                }
                Console.WriteLine();
            }
            Console.SetCursorPosition(0, palyaSorok + 1);
            Console.WriteLine(".: ide lőhetsz | O: Nem talált a lövés | X: talált a lövés");
        }

        static void MenuKiiras(int aknaszam)
        {
            Console.Clear();
            Console.WriteLine("--- Akna hatástalanító játék ---");
            Console.WriteLine($"Eltalált aknák száma: {talalatok}".PadRight(10));
            Console.WriteLine($"Maradt aknák: {aknaszam - talalatok}".PadRight(10));

        }

        static bool Loves(char[,] palya, int palyaSorok, int palyaOszlopok, int aknaszam)
        {
            string lovesSor;
            int lovesIntSora = 0;
            string lovesOszlop;
            int lovesIntOszlopa = 0;
            bool talalt = false;
            bool hiba = false;


            do
            {
                if (mapOn)
                {

                    Console.SetCursorPosition(0, palyaSorok + 4);
                    Console.WriteLine("".PadRight(100));
                    Console.SetCursorPosition(0, palyaSorok + 3);
                    Console.WriteLine("".PadRight(100));
                    Console.SetCursorPosition(0, palyaSorok + 3);
                }
                else
                {
                    Console.SetCursorPosition(0, 4);
                    Console.Write("".PadRight(100));
                    Console.SetCursorPosition(0, 5);
                    Console.Write("".PadRight(100));
                    Console.SetCursorPosition(0, 4);
                }

                if (hiba)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Hibás adat".PadRight(100));
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.Write($"Írd be melyik sorba szeretnél lőni(1-{palyaSorok}, exit a kilépéshez, map a pálya eltüntetéséhez): ");
                lovesSor = Console.ReadLine();
                if (lovesSor.ToLower() == "exit")
                {
                    Console.WriteLine("Kilépés...");
                    return true;
                }
                if (lovesSor.ToLower() == "map")
                {
                    mapOn = !mapOn;
                    if (mapOn)
                    {
                        PalyaRajzolas(palya, palyaSorok, palyaOszlopok, aknaszam);
                    }
                    else
                    {
                        MenuKiiras(aknaszam);
                    }
                    continue;
                }
                lovesIntSora = Convert.ToInt32(lovesSor);
                Console.WriteLine("".PadRight(60));
                hiba = true;
            }
            while (lovesIntSora < 1 || lovesIntSora > palyaSorok);

            hiba = false;

            do
            {
                if (mapOn)
                {
                    Console.SetCursorPosition(0, palyaSorok + 4);
                    Console.WriteLine("".PadRight(100));
                    Console.SetCursorPosition(0, palyaSorok + 3);
                    Console.WriteLine("".PadRight(100));
                    Console.SetCursorPosition(0, palyaSorok + 3);
                }
                else
                {
                    Console.SetCursorPosition(0, 4);
                    Console.Write("".PadRight(100));
                    Console.SetCursorPosition(0, 5);
                    Console.Write("".PadRight(100));
                    Console.SetCursorPosition(0, 4);
                }

                if (hiba)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Hibás adat".PadRight(100));
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.Write($"Írd be melyik oszlopba szeretnél lőni(1-{palyaOszlopok}, exit a kilépéshez, map a pálya eltüntetéséhez): ");
                lovesOszlop = Console.ReadLine();
                if (lovesOszlop.ToLower() == "exit")
                {
                    Console.WriteLine("Kilépés...");
                    return true;
                }
                if (lovesOszlop.ToLower() == "map")
                {
                    mapOn = !mapOn;
                    if (mapOn)
                    {
                        PalyaRajzolas(palya, palyaSorok, palyaOszlopok, aknaszam);
                    }
                    else
                    {
                        MenuKiiras(aknaszam);
                    }
                    continue;
                }
                lovesIntOszlopa = Convert.ToInt32(lovesOszlop);
                Console.WriteLine("".PadRight(60));
                hiba = true;
            }
            while (lovesIntOszlopa < 1 || lovesIntOszlopa > palyaOszlopok);

            if (palya[lovesIntSora - 1, lovesIntOszlopa - 1] == '#')
            {
                talalt = true;
            }

            if (talalt)
            {
                talalatok++;
                palya[lovesIntSora - 1, lovesIntOszlopa - 1] = 'X';
            }
            else
            {
                palya[lovesIntSora - 1, lovesIntOszlopa - 1] = 'O';
            }
            lovesSzam++;

            Kereso(palya, lovesIntSora, lovesIntOszlopa);

            return false;
        }

        static void Kereso(char[,] palya, int lovesSor, int lovesOszlop)
        {
            iranyok.Clear();
            lovesSor--;
            lovesOszlop--;

            int sorokSzama = palya.GetLength(0) - 1;
            int oszlopokSzama = palya.GetLength(1) - 1;

            int[] sorMuvelet = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] oszlopMuvelet = { -1, 0, 1, -1, 1, -1, 0, 1 };
            string[] iranyNevek = { "Észak-Nyugat", "Észak", "Észak-Kelet", "Nyugat", "Kelet", "Dél-Nyugat", "Dél", "Dél-Kelet" };

            for (int i = 0; i < 8; i++)
            {
                int vizsgaltSor = lovesSor + sorMuvelet[i];
                int vizsgaltOszlop = lovesOszlop + oszlopMuvelet[i];
                if (vizsgaltSor >= 0 && vizsgaltSor < sorokSzama && vizsgaltOszlop >= 0 && vizsgaltOszlop < oszlopokSzama)
                {
                    char vizsgaltMezo = palya[vizsgaltSor, vizsgaltOszlop];
                    if (vizsgaltMezo == '#')
                    {
                        iranyok.Add(iranyNevek[i]);
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            Random rndSzam = new Random();

            int palyaSorok;
            int palyaOszlopok;
            int aknaSzam;

            bool hiba = false;

            do
            {
                Console.Clear();
                if (hiba)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Hibás adat");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.Write("Adja meg a pálya magasságát(5-20): ");
                palyaSorok = Convert.ToInt32(Console.ReadLine());
                hiba = true;
            } while (palyaSorok < 5 || palyaSorok > 20);

            hiba = false;

            do
            {
                Console.Clear();
                if (hiba)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Hibás adat");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.Write("Adja meg a pálya szélességét(5-70): ");
                palyaOszlopok = Convert.ToInt32(Console.ReadLine());
                hiba = true;
            } while (palyaOszlopok < 5 || palyaOszlopok > 70);

            int maxAknaSzam = (int)Math.Floor(palyaOszlopok * palyaSorok * 0.1);
            hiba = false;

            do
            {
                Console.Clear();
                if (hiba)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Hibás adat");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.Write($"Adja meg az aknák számát(1-{maxAknaSzam}): ");
                aknaSzam = Convert.ToInt32(Console.ReadLine());
                Console.Clear();
                hiba = true;
            } while (aknaSzam < 1 || aknaSzam > maxAknaSzam);

            Console.Clear();

            char[,] palya = new char[palyaSorok, palyaOszlopok];

            for (int idxSor = 0; idxSor <= palyaSorok - 1; idxSor++)
            {
                for (int idxOszlop = 0; idxOszlop <= palyaOszlopok - 1; idxOszlop++)
                {
                    palya[idxSor, idxOszlop] = '.';
                }
            }

            for (int idx = 0; idx < aknaSzam; idx++)
            {
                palya[rndSzam.Next(0, palyaSorok - 1), rndSzam.Next(0, palyaOszlopok - 1)] = '#';
            }

            bool kilepes = false;

            do
            {
                if (mapOn)
                {
                    PalyaRajzolas(palya, palyaSorok, palyaOszlopok, aknaSzam);
                }

                kilepes = Loves(palya, palyaSorok, palyaOszlopok, aknaSzam);
                if (kilepes)
                {
                    break;
                }
            } while (aknaSzam - talalatok != 0);

            if (aknaSzam - talalatok == 0)
            {
                Console.WriteLine("Nyertél!");
            }
        }
    }
}
