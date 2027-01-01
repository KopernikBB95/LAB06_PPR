namespace Lab06;

class Program
{
    static void Main(string[] args)
    {
        int[] ekwipunek = { 120, 45, 80, 250, 15, 90, 300, 45 };

        if (ekwipunek == null || ekwipunek.Length == 0)
        {
            Console.WriteLine("Tablica jest pusta.");
            return;
        }
        int sumaEq = ekwipunek.Sum();
        int minEq = ekwipunek.Min();
        int maxEq = ekwipunek.Max();
        double sredniaEq = ekwipunek.Average();
        Console.WriteLine($"Ekwipunek: {string.Join(" ", ekwipunek)}");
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

    }

    static int[] FiltrujEkwipunek(int[] dane, int minimalnaWartosc)
    {
        return dane
        .Where(x => x >= minimalnaWartosc)
        .OrderByDescending(x => x)
        .ToArray();
    }
}