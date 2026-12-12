namespace aknahatastalanitas
{
    internal class Program
    {
        static int talalatok = 0;

        static void palyaRajzolas(char[,] palya, int palyaSorok, int palyaOszlopok, int aknaszam)
        {
            Console.Clear();
            Console.Write("--- Akna hatástalanító játék ---");
            Console.SetCursorPosition(palyaOszlopok + 2, 0);
            Console.WriteLine($"Eltalált aknák száma: {talalatok}".PadRight(10));
            Console.SetCursorPosition(palyaOszlopok + 2, 1);
            Console.WriteLine($"Maradt aknák: {aknaszam - talalatok}".PadRight(10));
            Console.SetCursorPosition(0, 1);
            for (int idxSor = 0; idxSor <= palyaSorok - 1; idxSor++)
            {
                for (int idxOszlop = 0; idxOszlop <= palyaOszlopok - 1; idxOszlop++)
                {
                    //if (palya[idxSor, idxOszlop] == '#')
                    //{
                    //    Console.Write('.');
                    //}
                    //else
                    //{
                    Console.Write(palya[idxSor, idxOszlop]);
                    //}
                }
                Console.WriteLine();
            }
            Console.SetCursorPosition(0, palyaSorok + 1);
            Console.WriteLine(".: ide lőhetsz | O: Nem talált a lövés | X: talált a lövés");
        }

        static bool loves(char[,] palya, int palyaSorok, int palyaOszlopok)
        {
            string lovesSor;
            int lovesIntSora;
            string lovesOszlop;
            int lovesIntOszlopa;
            bool talalt = false;
            bool hiba = false;


            do
            {
                Console.SetCursorPosition(0, palyaSorok + 4);
                Console.WriteLine("".PadRight(60));
                Console.SetCursorPosition(0, palyaSorok + 3);
                Console.WriteLine("".PadRight(60));
                Console.SetCursorPosition(0, palyaSorok + 3);

                if (hiba)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Hibás adat".PadRight(60));
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.Write($"Írd be melyik sorba szeretnél lőni(1-{palyaSorok}, exit a kilépéshez): ");
                lovesSor = Console.ReadLine();
                if (lovesSor.ToLower() == "exit")
                {
                    Console.WriteLine("Kilépés...");
                    return true;
                }
                lovesIntSora = Convert.ToInt32(lovesSor);
                Console.WriteLine("".PadRight(60));
                hiba = true;
            }
            while (lovesIntSora < 1 || lovesIntSora > palyaSorok);

            hiba = false;

            do
            {
                Console.SetCursorPosition(0, palyaSorok + 4);
                Console.WriteLine("".PadRight(60));
                Console.SetCursorPosition(0, palyaSorok + 3);
                Console.WriteLine("".PadRight(60));
                Console.SetCursorPosition(0, palyaSorok + 3);

                if (hiba)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Hibás adat".PadRight(60));
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.Write($"Írd be melyik oszlopba szeretnél lőni(1-{palyaOszlopok}, exit a kilépéshez): ");
                lovesOszlop = Console.ReadLine();
                if (lovesOszlop.ToLower() == "exit")
                {
                    Console.WriteLine("Kilépés...");
                    return true;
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
            return false;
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

            bool kilepes;

            do
            {
                palyaRajzolas(palya, palyaSorok, palyaOszlopok, aknaSzam);

                kilepes = loves(palya, palyaSorok, palyaOszlopok);
            } while (aknaSzam-talalatok != 0 || kilepes);
        }
    }
}
