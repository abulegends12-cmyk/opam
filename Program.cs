using System;
using System.Globalization;
using System.Text;

namespace Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            // Демонстраційний масив для лабораторної 9.
            double[] demoValues = new double[100];
            int demoCount = 0;

            // Паралельні масиви для сутності «книга» (лабораторна 10).
            const int Capacity = 100;

            int[] bookIds = new int[Capacity];
            string[] bookTitles = new string[Capacity];
            string[] bookAuthors = new string[Capacity];
            int[] bookYears = new int[Capacity];
            int[] bookGenres = new int[Capacity];
            int[] bookPages = new int[Capacity];
            double[] bookPrices = new double[Capacity];
            bool[] bookAvailable = new bool[Capacity];

            int bookCount = 0;
            int nextBookId = 1;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                // Якщо ввід завершився (перенаправлене введення), виходимо з меню.
                if (choice == null)
                {
                    break;
                }

                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintBooks(bookIds, bookTitles, bookAuthors, bookYears, bookGenres, bookPages, bookPrices, bookAvailable, bookCount);
                        Pause();
                        break;

                    case "2":
                        AddBook(bookIds, bookTitles, bookAuthors, bookYears, bookGenres, bookPages, bookPrices, bookAvailable, ref bookCount, ref nextBookId, Capacity);
                        Pause();
                        break;

                    case "3":
                        SeedBooks(bookIds, bookTitles, bookAuthors, bookYears, bookGenres, bookPages, bookPrices, bookAvailable, ref bookCount, ref nextBookId, Capacity);
                        Pause();
                        break;

                    case "4":
                        ShowAbout();
                        Pause();
                        break;

                    case "5":
                        ShowCostTable();
                        Pause();
                        break;

                    case "6":
                        ShowGenreMatrix();
                        Pause();
                        break;

                    case "7":
                        double newValue = ReadDouble("Значення: ", -1000000, 1000000);
                        AddValue(demoValues, ref demoCount, newValue, demoValues.Length);
                        PrintValues(demoValues, demoCount);
                        Pause();
                        break;

                    case "8":
                        PrintValues(demoValues, demoCount);
                        Pause();
                        break;

                    case "9":
                        if (demoCount == 0)
                        {
                            Console.WriteLine("Масив порожній — статистики немає.");
                        }
                        else
                        {
                            double sum;
                            double average;
                            double max;
                            int maxIndex;
                            Statistics(demoValues, demoCount, out sum, out average);
                            FindMax(demoValues, demoCount, out max, out maxIndex);
                            Console.WriteLine($"Сума: {sum:F2}");
                            Console.WriteLine($"Середнє: {average:F2}");
                            Console.WriteLine($"Найбільше: {max:F2} (№{maxIndex + 1})");
                        }
                        Pause();
                        break;

                    case "10":
                        if (demoCount == 0)
                        {
                            Console.WriteLine("Масив порожній — нічого видаляти.");
                        }
                        else
                        {
                            int index = ReadInt($"Номер елемента (1–{demoCount}): ", 1, demoCount);
                            RemoveAt(demoValues, ref demoCount, index - 1);
                            PrintValues(demoValues, demoCount);
                        }
                        Pause();
                        break;

                    case "11":
                        DemonstrateValueAndReference();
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

        static void ShowMenu()
        {
            Console.WriteLine("=== Бібліотека ===");
            Console.WriteLine("Користувач: student");
            Console.WriteLine();
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — заповнити демонстраційними записами");
            Console.WriteLine("4 — довідка про тему");
            Console.WriteLine("5 — таблиця вартості друку");
            Console.WriteLine("6 — зведена таблиця за жанрами");
            Console.WriteLine("7 — додати число в демо-масив");
            Console.WriteLine("8 — показати демо-масив");
            Console.WriteLine("9 — статистика демо-масиву");
            Console.WriteLine("10 — видалити число з демо-масиву");
            Console.WriteLine("11 — демонстрація ref і масиву");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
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
            double from = ReadDouble("Початок (сторінок): ", 1, 5000);
            double to = ReadDouble("Кінець (сторінок): ", from, 5000);
            double step = ReadDouble("Крок: ", 0.1, 1000);

            PrintCostTable(from, to, step);
        }

        static void PrintCostTable(double from, double to, double step)
        {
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
                double cost = CalculatePrintCost(x, 0.35, 45);
                Console.WriteLine($"{x,10:F1}{cost,16:F2}");
            }
        }

        static double CalculatePrintCost(double pages, double pricePerPage, double binding)
        {
            double cost = binding + pages * pricePerPage;
            if (pages >= 300)
            {
                cost *= 0.95;
            }
            return cost;
        }

        static void ShowGenreMatrix()
        {
            int rows = ReadInt("Кількість жанрів (0 — скасувати): ", 0, 6);
            if (rows == 0)
            {
                Console.WriteLine("Побудову скасовано.");
                return;
            }

            int cols = ReadInt("Кількість десятиліть (0 — скасувати): ", 0, 10);
            if (cols == 0)
            {
                Console.WriteLine("Побудову скасовано.");
                return;
            }

            PrintGenreMatrix(rows, cols);
        }

        static void PrintGenreMatrix(int rows, int cols)
        {
            string[] genreNames = { "роман", "детектив", "фантастика", "наукова", "поезія", "дитяча" };
            int[] columnTotals = new int[cols];
            int grandTotal = 0;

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
                    columnTotals[col - 1] += value;
                    grandTotal += value;
                }

                Console.WriteLine($"{rowTotal,9}");
            }

            Console.WriteLine(new string('-', 14 + cols * 8 + 9));
            Console.Write($"{"Разом",-14}");
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{columnTotals[col],8}");
            }
            Console.WriteLine($"{grandTotal,9}");
        }

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        static void PrintValues(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine($"{"№",4}{"Значення",14}");
            Console.WriteLine(new string('-', 18));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4}{values[i],14:F2}");
            }
        }

        static void FindMax(double[] values, int count, out double max, out int index)
        {
            if (count <= 0)
            {
                max = 0;
                index = -1;
                return;
            }

            max = values[0];
            index = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                    index = i;
                }
            }
        }

        static void Statistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;

            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Неправильний номер — масив не змінено.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            Console.WriteLine($"Видалено елемент №{index + 1}.");
        }

        static void TryChangeInt(int value)
        {
            value = 999;
        }

        static void ChangeArray(int[] values)
        {
            if (values.Length > 0)
            {
                values[0] = 999;
            }
        }

        static void DemonstrateValueAndReference()
        {
            int number = 5;
            int[] array = { 5, 6, 7 };

            Console.WriteLine($"До виклику: number = {number}, array[0] = {array[0]}");
            TryChangeInt(number);
            ChangeArray(array);
            Console.WriteLine($"Після виклику: number = {number}, array[0] = {array[0]}");
            Console.WriteLine("int передано копією, а масив — посиланням на ті самі дані.");
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input != null && input.Trim().Length > 0)
                {
                    return input.Trim();
                }

                Console.WriteLine("Поле не може бути порожнім.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                string answer = input == null ? string.Empty : input.Trim().ToLowerInvariant();

                if (answer == "так" || answer == "т" || answer == "1" || answer == "yes")
                {
                    return true;
                }

                if (answer == "ні" || answer == "н" || answer == "0" || answer == "no")
                {
                    return false;
                }

                Console.WriteLine("Відповідайте «так» або «ні».");
            }
        }

        static void PutBook(
            int[] ids, string[] titles, string[] authors, int[] years,
            int[] genres, int[] pages, double[] prices, bool[] available,
            ref int count, ref int nextId,
            string title, string author, int year, int genre, int pageCount,
            double price, bool isAvailable)
        {
            ids[count] = nextId;
            titles[count] = title;
            authors[count] = author;
            years[count] = year;
            genres[count] = genre;
            pages[count] = pageCount;
            prices[count] = price;
            available[count] = isAvailable;

            count++;
            nextId++;
        }

        static void AddBook(
            int[] ids, string[] titles, string[] authors, int[] years,
            int[] genres, int[] pages, double[] prices, bool[] available,
            ref int count, ref int nextId, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене — видаліть щось зайве.");
                return;
            }

            string title = ReadText("Назва: ");
            string author = ReadText("Автор: ");
            int year = ReadInt("Рік видання (1800–2026): ", 1800, 2026);
            int genre = ReadInt("Код жанру (1–6): ", 1, 6);
            int pageCount = ReadInt("Кількість сторінок (1–5000): ", 1, 5000);
            double price = ReadDouble("Ціна (0–10000): ", 0, 10000);
            bool isAvailable = ReadBool("Доступна (так/ні): ");

            PutBook(ids, titles, authors, years, genres, pages, prices, available,
                ref count, ref nextId, title, author, year, genre, pageCount, price, isAvailable);

            Console.WriteLine($"Додано книжку №{ids[count - 1]}.");
        }

        static void PrintBooks(
            int[] ids, string[] titles, string[] authors, int[] years,
            int[] genres, int[] pages, double[] prices, bool[] available, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4}  {"Назва",-28} {"Автор",-22} {"Рік",5} {"Жанр",5} {"Стор.",5} {"Ціна",10}  {"Доступна",8}");
            Console.WriteLine(new string('-', 96));

            for (int i = 0; i < count; i++)
            {
                string mark = available[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],4}  {titles[i],-28} {authors[i],-22} {years[i],5} {genres[i],5} {pages[i],5} {prices[i],10:F2}  {mark,8}");
            }

            Console.WriteLine();
            Console.WriteLine($"Записів: {count}.");
            Console.WriteLine($"Загальна вартість фонду: {TotalFundValue(prices, count):F2} грн.");
            Console.WriteLine($"Середня ціна книжки: {AveragePrice(prices, count):F2} грн.");
        }

        static double TotalFundValue(double[] prices, int count)
        {
            double total = 0;

            for (int i = 0; i < count; i++)
            {
                total += prices[i];
            }

            return total;
        }

        static double AveragePrice(double[] prices, int count)
        {
            if (count == 0)
            {
                return 0;
            }

            return TotalFundValue(prices, count) / count;
        }

        static void SeedBooks(
            int[] ids, string[] titles, string[] authors, int[] years,
            int[] genres, int[] pages, double[] prices, bool[] available,
            ref int count, ref int nextId, int capacity)
        {
            const int seedSize = 6;

            if (count + seedSize > capacity)
            {
                Console.WriteLine("Недостатньо місця для демонстраційних записів.");
                return;
            }

            PutBook(ids, titles, authors, years, genres, pages, prices, available,
                ref count, ref nextId, "Тигролови", "Іван Багряний", 1944, 1, 320, 210.50, true);
            PutBook(ids, titles, authors, years, genres, pages, prices, available,
                ref count, ref nextId, "Місто", "Валер'ян Підмогильний", 1928, 1, 280, 185.00, false);
            PutBook(ids, titles, authors, years, genres, pages, prices, available,
                ref count, ref nextId, "Лісова пісня", "Леся Українка", 1911, 5, 160, 140.00, true);
            PutBook(ids, titles, authors, years, genres, pages, prices, available,
                ref count, ref nextId, "Дюна", "Френк Герберт", 1965, 3, 640, 390.00, true);
            PutBook(ids, titles, authors, years, genres, pages, prices, available,
                ref count, ref nextId, "Собака Баскервілів", "Артур Конан Дойл", 1902, 2, 256, 175.50, false);
            PutBook(ids, titles, authors, years, genres, pages, prices, available,
                ref count, ref nextId, "Кобзар", "Тарас Шевченко", 1840, 5, 400, 260.00, true);

            Console.WriteLine($"Додано {seedSize} демонстраційних записів.");
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                int value;

                if (int.TryParse(input, out value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                double value;

                string normalized = input == null ? string.Empty : input.Trim().Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                    && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }
    }
}
