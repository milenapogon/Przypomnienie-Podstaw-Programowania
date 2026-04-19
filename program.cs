using System;

class Program
{
    static void Kalkulator()
    {
        Console.Write("Podaj pierwszą liczbę: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Podaj drugą liczbę: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.Write("Podaj operacje (+, -, *, /): ");
        string op = Console.ReadLine();

        switch (op)
        {
            case "+":
                Console.WriteLine("Wynik: " + (a + b));
                break;
            case "-":
                Console.WriteLine("Wynik: " + (a - b));
                break;
            case "*":
                Console.WriteLine("Wynik: " + (a * b));
                break;
            case "/":
                if (b != 0)
                    Console.WriteLine("Wynik: " + (a / b));
                else
                    Console.WriteLine("Nie można dzielic przez 0");
                break;
            default:
                Console.WriteLine("Nieznana operacja");
                break;
        }
    }

    static void Konwerter()
    {
        Console.Write("Wybierz konwersje (C lub F: ");
        string wybor = Console.ReadLine().ToUpper();

        if (wybor == "C")
        {
            Console.Write("Podaj temperature w °C: ");
            double c = Convert.ToDouble(Console.ReadLine());
            double f = c * 1.8 + 32;
            Console.WriteLine($"{c}°C = {f}°F");
        }
        else if (wybor == "F")
        {
            Console.Write("Podaj temperature w °F: ");
            double f = Convert.ToDouble(Console.ReadLine());
            double c = (f - 32) / 1.8;
            Console.WriteLine($"{f}°F = {c}°C");
        }
        else
        {
            Console.WriteLine("Niepoprawny wybór");
        }
    }

    static void SredniaOcen()
    {
        Console.Write("Podaj liczbę ocen:");
        int n = Convert.ToInt32(Console.ReadLine());

        double suma = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Podaj ocenę {i + 1}: ");
            double ocena = Convert.ToDouble(Console.ReadLine());
            suma += ocena;
        }

        double srednia = suma / n;
        Console.WriteLine($"Średnia: {srednia:F2}");

        if (srednia >= 3.0)
            Console.WriteLine("Uczeń zdał");
        else
            Console.WriteLine("Uczeń nie zdał");
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.WriteLine("\n--- Wybierz: ---");
            Console.WriteLine("1. Kalkulator");
            Console.WriteLine("2. Konwerter temperatur");
            Console.WriteLine("3. Średnia ocen");
            Console.WriteLine("0. Wyjście");

            Console.Write("Wybierz opcję: ");
            string wybor = Console.ReadLine();

            switch (wybor)
            {
                case "1":
                    Kalkulator();
                    break;
                case "2":
                    Konwerter();
                    break;
                case "3":
                    SredniaOcen();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Niepoprawny wybór");
                    break;
            }
        }
    }
}
