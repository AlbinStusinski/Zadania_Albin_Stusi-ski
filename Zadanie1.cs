
using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj pierwszą liczbę: ");
        double liczba1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Podaj drugą liczbę: ");
        double liczba2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Wybierz działanie (+, -, *, /): ");
        string dzialanie = Console.ReadLine();

        double wynik = 0;

        if (dzialanie == "+")
        {
            wynik = liczba1 + liczba2;
        }
        else if (dzialanie == "-")
        {
            wynik = liczba1 - liczba2;
        }
        else if (dzialanie == "*")
        {
            wynik = liczba1 * liczba2;
        }
        else if (dzialanie == "/")
        {
            if (liczba2 != 0)
            {
                wynik = liczba1 / liczba2;
            }
            else
            {
                Console.WriteLine("Nie można dzielić przez zero");
                return;
            }
        }
        else
        {
            Console.WriteLine("Nieprawidłowe działanie");
            return;
        }

        Console.WriteLine("Wynik: " + wynik);
    }
}
