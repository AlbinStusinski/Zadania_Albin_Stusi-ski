using System;
class Program
{
    static void Main()
    {
        Console.Write("Wybierz konwersję (C lub F): ");
        string wybor = Console.ReadLine();

        Console.Write("Podaj temperaturę: ");
        double temperatura = Convert.ToDouble(Console.ReadLine());
        double wynik;

        if (wybor == "C" || wybor == "c")
        {
            wynik = temperatura * 1.8 + 32;
            Console.WriteLine("Temperatura w Fahrenheitach: " + wynik);
        }
        // Fahrenheity na Celsjusze
        else if (wybor == "F" || wybor == "f")
        {
            wynik = (temperatura - 32) / 1.8;
            Console.WriteLine("Temperatura w Celsjuszach: " + wynik);
        }
        else
        {
            Console.WriteLine("Nieprawidłowy wybór");
        }
    }
}
