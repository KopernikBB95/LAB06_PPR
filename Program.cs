namespace Lab06;

class Program
{
    static void Main(string[] args)
    {
        int[] ekwipunek = { 120, 45, 80, 250, 15, 90, 300, 45 };
        int[] nominaly = { 100, 50, 20, 10, 5, 2, 1 };

        if (ekwipunek == null || ekwipunek.Length == 0)
        {
            Console.WriteLine("Tablica jest pusta.");
            return;
        }
        int sumaEq = ekwipunek.Sum();
        int minEq = ekwipunek.Min();
        int maxEq = ekwipunek.Max();
        double sredniaEq = ekwipunek.Average();
        Console.WriteLine($"Zadanie 1. \nEkwipunek: {string.Join(" ", ekwipunek)}");
        Console.WriteLine($"Łączna wartość: {sumaEq}");
        Console.WriteLine($"Najmniejsza wartość: {minEq}");
        Console.WriteLine($"Największa wartość: {maxEq}");
        Console.WriteLine($"Średnia wartość: {sredniaEq:F2}");
        int minimalnaWartosc;
        while (true)
        {
            Console.Write("Podaj minimalną wartość przedmiotu: ");
            bool prawidlowaWartosc = int.TryParse(Console.ReadLine(), out minimalnaWartosc);
            if (!prawidlowaWartosc)
            {
                Console.WriteLine("Podaj liczbe, a nie tekst, ani liczbe po przecinku");
                continue;
            }
            if (minimalnaWartosc < 0)
            {
                Console.WriteLine("Wartość nie może być ujemna");
                continue;
            }
            break;
        }
        int[] eqFiltrowany = FiltrujEkwipunek(ekwipunek, minimalnaWartosc);
        int sumaEqFiltrowany = eqFiltrowany.Sum();
        int liczbaPrzedmiotow = eqFiltrowany.Count();
        if (eqFiltrowany.Length == 0)
        {
            Console.WriteLine($"Łączna wartość przedmiotów o minimalnej wartości {minimalnaWartosc}: 0");
            Console.WriteLine($"Liczba przedmiotów o minimalnej wartości {minimalnaWartosc}: 0");
        }
        else
        {
            Console.WriteLine($"Ekwipunek o minimalnej wartości {minimalnaWartosc}: {string.Join(" ", eqFiltrowany)}");
            Console.WriteLine($"Łączna wartość ekwipunku o minimalnej wartości {minimalnaWartosc}: {sumaEqFiltrowany}");
            Console.WriteLine($"Ilość przedmiotów o minimalnej wartości {minimalnaWartosc}: {liczbaPrzedmiotow}");
        }
        Console.WriteLine();
        Console.WriteLine("Zadanie 2.\nRozmienianie zlota.");
        Console.WriteLine($"Dostępne nominały: {string.Join(" ", nominaly)}");
        double kwota;
        while (true)
        {
            Console.Write("Podaj ilość złota którą chcesz rozmienić: ");
            bool prawidlowaWartosc = double.TryParse(Console.ReadLine(), out kwota);
            if (!prawidlowaWartosc)
            {
                Console.WriteLine("Podaj liczbę (może być oddzielona przecinkiem), a nie tekst.");
                continue;
            }
            if (double.IsNaN(kwota) || double.IsInfinity(kwota))
            {
                Console.WriteLine("Liczba nie moze być NaN albo nieskończona :)");
                continue;
            }
            if (kwota <= 0)
            {
                Console.WriteLine("Wartość musi być większa od 0.");
                continue;
            }
            break;
        }
        Console.WriteLine($"Ilość złota: {kwota}");
        RozmienZloto(kwota, nominaly);
    }

    static int[] FiltrujEkwipunek(int[] dane, int minimalnaWartosc)
    {
        return dane
        .Where(x => x >= minimalnaWartosc)
        .OrderByDescending(x => x)
        .ToArray();
    }
    static void RozmienZloto(double kwota, int[] nominaly)
    {
        if (kwota == 0 || nominaly == null || nominaly.Length == 0)
        {
            Console.WriteLine($"Reszta: {kwota:F2}");
            return;
        }

        int nominal = nominaly[0];
        int iloscNominalow = (int)(kwota / nominal);

        if (iloscNominalow > 0)
        {
            Console.WriteLine($"Nominal {nominal}: Ilość monet: {iloscNominalow}");
        }

        double nowaKwota = Math.Round(kwota - (iloscNominalow * nominal), 2);
        int[] pozostaleNominaly = nominaly.Skip(1).ToArray();
        RozmienZloto(nowaKwota, pozostaleNominaly);
    }
}