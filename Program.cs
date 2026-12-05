using System;
using System.Text;

namespace Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Бібліотека ===");
                Console.WriteLine("Користувач: student");
                Console.WriteLine();
                Console.WriteLine("1 — довідка про тему");
                Console.WriteLine("2 — таблиця вартості друку");
                Console.WriteLine("3 — зведена таблиця за жанрами");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        ShowCostTable();
                        Pause();
                        break;

                    case "3":
                        ShowGenreMatrix();
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            if (!Console.IsInputRedirected)
            {
                Console.ReadKey(true);
            }
            try
            {
                Console.Clear();
            }
            catch (System.IO.IOException)
            {
                // Якщо вивід перенаправлено, очищення екрана недоступне.
            }
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема: Бібліотека.");
            Console.WriteLine("Сутність: книга.");
            Console.WriteLine();
            Console.WriteLine($"{"№",3}  {"Поле",-20}{"Тип",-10}Обмеження");
            Console.WriteLine($"{"1",3}  {"Номер",-20}{"int",-10}призначає програма");
            Console.WriteLine($"{"2",3}  {"Назва",-20}{"string",-10}не порожня");
            Console.WriteLine($"{"3",3}  {"Автор",-20}{"string",-10}не порожній");
            Console.WriteLine($"{"4",3}  {"Рік видання",-20}{"int",-10}1800–2026");
            Console.WriteLine($"{"5",3}  {"Код жанру",-20}{"int",-10}1–6");
            Console.WriteLine($"{"6",3}  {"Сторінок",-20}{"int",-10}1–5000");
            Console.WriteLine($"{"7",3}  {"Ціна",-20}{"double",-10}0–10000");
            Console.WriteLine($"{"8",3}  {"Доступна",-20}{"bool",-10}так/ні");
            Console.WriteLine();
            Console.WriteLine("Підсумкова величина: загальна вартість фонду (сума цін).");
        }

        static void ShowCostTable()
        {
            double from = ReadNumber("Початок (сторінок): ", 1, 5000);
            double to = ReadNumber("Кінець (сторінок): ", from, 5000);
            double step = ReadNumber("Крок: ", 0.1, 1000);

            if (step <= 0 || from > to)
            {
                Console.WriteLine("Некоректні межі або крок.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"Сторінок",10}{"Вартість, грн",16}");
            Console.WriteLine(new string('-', 26));

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double cost = CalculatePrintCost(x);
                Console.WriteLine($"{x,10:F1}{cost,16:F2}");
            }
        }

        static double CalculatePrintCost(double pages)
        {
            double cost = 45 + pages * 0.35;
            if (pages >= 300)
            {
                cost *= 0.95;
            }
            return cost;
        }

        static void ShowGenreMatrix()
        {
            PrintGenreMatrix(6, 5);
        }

        static void PrintGenreMatrix(int rows, int cols)
        {
            string[] genreNames = { "роман", "детектив", "фантастика", "наукова", "поезія", "дитяча" };

            Console.Write($"{"Жанр",-14}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{(1950 + col * 10) + "-і",8}");
            }
            Console.WriteLine($"{"Разом",9}");

            for (int row = 1; row <= rows; row++)
            {
                string name = row <= genreNames.Length ? genreNames[row - 1] : "жанр " + row;
                Console.Write($"{name,-14}");
                int rowTotal = 0;

                for (int col = 1; col <= cols; col++)
                {
                    int value = (row * 7 + col * 5 + 3) % 10;
                    Console.Write($"{value,8}");
                    rowTotal += value;
                }

                Console.WriteLine($"{rowTotal,9}");
            }
        }

        static double ReadNumber(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                double value;

                if (double.TryParse(input, out value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }
    }
}
