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
            Console.WriteLine("Поля: назва, автор, рік видання, жанр, сторінки, ціна, доступність.");
        }
    }
}
