namespace aknahatastalanitas
{
    internal class Program
    {
        static void palyaRajzolas(char[,] palya, int palyaSorok, int palyaOszlopok)
        {
            Console.Clear();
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
        }

        static bool loves(char[,] palya, int palyaSorok, int palyaOszlopok) 
        {
            int lovesSor;
            int lovesOszlop;
            bool talalt = false;

            do
            {
                Console.Write($"Írd be melyik sorba szeretnél lőni(1-{palyaSorok}): ");
                lovesSor = Convert.ToInt32(Console.ReadLine());
            }
            while (lovesSor < 1 || lovesSor > palyaSorok);
            do
            {
                Console.Write($"Írd be melyik oszlopba szeretnél lőni(1-{palyaSorok}): ");
                lovesOszlop = Convert.ToInt32(Console.ReadLine());
            }
            while (lovesOszlop < 1 || lovesOszlop > palyaOszlopok);

            if (palya[lovesSor-1, lovesOszlop-1] == '#')
            {
                talalt = true;
            }

            if (talalt) 
            {
                palya[lovesSor-1, lovesOszlop-1] = 'X';
            }
            else
            {
                palya[lovesSor-1, lovesOszlop-1] = 'O';
            }

            return talalt;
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
                    Console.ForegroundColor = ConsoleColor.Red;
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
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Hibás adat");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.Write("Adja meg a pálya szélességét(5-70): ");
                palyaOszlopok = Convert.ToInt32(Console.ReadLine());
                hiba = true;
            } while (palyaOszlopok < 5 || palyaOszlopok > 70);

            int maxAknaSzam = (int)Math.Floor(palyaOszlopok * palyaSorok * 0.1);

            do
            {
                Console.Write($"Adja meg az aknák számát(1-{maxAknaSzam}): ");
                aknaSzam = Convert.ToInt32(Console.ReadLine());
                Console.Clear();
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

            palyaRajzolas(palya, palyaSorok, palyaOszlopok);

            do
            {
                loves(palya, palyaSorok, palyaOszlopok);

                palyaRajzolas(palya, palyaSorok, palyaOszlopok);
            } while (true);
        }
    }
}
