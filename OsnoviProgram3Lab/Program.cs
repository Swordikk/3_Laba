using System;
using System.Diagnostics;

class Program
{

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (double.TryParse(input, out double value))
                return value;
            Console.WriteLine("Ошибка: введите число (например 3,14).");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
        }
    }

    static double CalculateFunction(double a, double b)
    {
        return Math.PI * Math.Log(Math.Pow(b, 5)) / (Math.Sin(a) + 1);
    }

    static void PlayGuessGame(double correctAnswer)
    {
        int tryCount = 3;

        while (tryCount > 0)
        {
            double answer = ReadDouble("Введите ответ: ");

            if (answer == correctAnswer)
            {
                Console.WriteLine("Вы победили!");
                return;
            }

            tryCount--;

            if (tryCount == 2)
                Console.WriteLine($"Неверный ответ, у вас осталось {tryCount} попытки");
            else if (tryCount == 1)
                Console.WriteLine($"Неверный ответ, у вас осталось {tryCount} попытка");
            else
            {
                Console.WriteLine($"Правильный ответ {correctAnswer}, Вы проиграли!");
                Console.Beep(300, 300);
                Console.Beep(600, 300);
                Console.Beep(900, 300);
            }
        }
    }

    static void GuessGame()
    {
        double a;
        while (true)
        {
            a = ReadDouble("Введите значение для a: ");
            if (Math.Abs(Math.Sin(a) + 1) < 1e-12)
                Console.WriteLine("Ошибка: sin(a) = -1 — деление на 0. Введите другое a.");
            else
                break;
        }

        double b;
        while (true)
        {
            b = ReadDouble("Введите значение для b: ");
            if (b <= 0)
                Console.WriteLine("Ошибка: b должно быть больше 0 (иначе ln(b^5) не существует).");
            else
                break;
        }

        double result = CalculateFunction(a, b);
        double value = Math.Round(result, 2);

        PlayGuessGame(value);
    }

    static void AboutAutor()
    {
        Console.WriteLine();
        Console.WriteLine(@"     /\_/\");
        Console.WriteLine(@"    ( o.o )");
        Console.WriteLine(@"     > ^ <");
        Console.WriteLine();
        Console.WriteLine("  ╔══════════════════════════════════════════════╗");
        Console.WriteLine("  ║             ОБ АВТОРЕ                        ║");
        Console.WriteLine("  ╚══════════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine("        ███████╗██████╗ ███████╗");
        Console.WriteLine("        ██╔════╝██╔══██╗██╔════╝");
        Console.WriteLine("        █████╗  ██████╔╝█████╗  ");
        Console.WriteLine("        ██╔══╝  ██╔══██╗██╔══╝  ");
        Console.WriteLine("        ██║     ██║  ██║███████╗");
        Console.WriteLine("        ╚═╝     ╚═╝  ╚═╝╚══════╝");
        Console.WriteLine();
        Console.WriteLine("  ╔══════════════════════════════════════════════╗");
        Console.WriteLine("  ║  ФИО:    Артамонов Матвей Алексеевич         ║");
        Console.WriteLine("  ║  Группа: 6102-090301                         ║");
        Console.WriteLine("  ║  Лабораторная работа №3                      ║");
        Console.WriteLine("  ╚══════════════════════════════════════════════╝");
        Console.WriteLine();
    }

    static int[] BubbleSort(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            for (int j = 0; j < array.Length - 1 - i; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int t = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = t;
                }
            }
        }
        return array;
    }

    static int[] InsertionSort(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            int t = array[i];
            int j = i - 1;

            while (j >= 0 && array[j] > t)
            {
                array[j + 1] = array[j];
                j--;
            }

            array[j + 1] = t;
        }
        return array;
    }

    static int ReadArrayLength()
    {
        return ReadInt("Введите кол-во элементов в массиве от 1 до 10000: ", 1, 10000);
    }

    static int[] CreateArray(int n)
    {
        int[] array = new int[n];
        Random rnd = new Random();
        for (int i = 0; i < n; i++)
            array[i] = rnd.Next(-50, 51);
        return array;
    }

    static int[] CopyArray(int[] source)
    {
        return (int[])source.Clone();
    }

    static void PrintArray(int[] array)
    {
        if (array.Length > 10)
        {
            Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            return;
        }
        Console.WriteLine("{" + string.Join(", ", array) + "}");
    }

    static void PrintArrayFull(int[] array)
    {
        Console.WriteLine("{" + string.Join(", ", array) + "}");
    }

    static void CompareSorts(int[] original)
    {
        int[] forBubble = CopyArray(original);
        int[] forInsertion = CopyArray(original);

        Stopwatch sw = new Stopwatch();

        sw.Restart();
        BubbleSort(forBubble);
        sw.Stop();
        long bubbleTicks = sw.ElapsedTicks;

        sw.Restart();
        InsertionSort(forInsertion);
        sw.Stop();
        long insertionTicks = sw.ElapsedTicks;

        Console.WriteLine();
        Console.WriteLine("===== Сравнение времени =====");
        Console.WriteLine($"Пузырёк:  {bubbleTicks,12} тиков");
        Console.WriteLine($"Вставки:  {insertionTicks,12} тиков");

        if (bubbleTicks < insertionTicks)
            Console.WriteLine("→ Пузырьком быстрее");
        else if (insertionTicks < bubbleTicks)
            Console.WriteLine("→ Вставкой быстрее");
        else
            Console.WriteLine("→ Одинаково");
    }

    static void SortingArrays()
    {
        int n = ReadArrayLength();
        int[] array = CreateArray(n);

        bool running = true;
        while (running)
        {
            int choosen = 1;
            bool choice = true;

            while (choice)
            {
                Console.Clear();
                Console.WriteLine();
                Console.Write("♕ Ваш массив: ");
                PrintArray(array);
                Console.WriteLine();
                Console.WriteLine("===== Выберите метод сортировки =====");

                if (choosen == 1)
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine(" ▶ 1. Сортировка пузырьком ");
                    Console.ResetColor();
                }
                else Console.WriteLine("   1. Сортировка пузырьком ");

                if (choosen == 2)
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine(" ▶ 2. Сортировка вставками ");
                    Console.ResetColor();
                }
                else Console.WriteLine("   2. Сортировка вставками ");

                if (choosen == 3)
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine(" ▶ 3. Сравнить время двух методов ");
                    Console.ResetColor();
                }
                else Console.WriteLine("   3. Сравнить время двух методов ");

                Console.WriteLine();
                Console.WriteLine(" ↑ ↓ — навигация, Enter — выбор");

                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                    choosen = (choosen > 1) ? choosen - 1 : 3;
                else if (key == ConsoleKey.DownArrow)
                    choosen = (choosen < 3) ? choosen + 1 : 1;
                else if (key == ConsoleKey.Enter)
                    choice = false;
            }

            if (choosen == 1)
            {
                Console.Clear();
                Console.WriteLine("Идёт сортировка, подождите...");
                
                BubbleSort(array);
                Console.WriteLine("♕ Ваш массив был сортирован по методу пузырька ♕");
                PrintArrayFull(array);
                running = false;
            }
            else if (choosen == 2)
            {
                Console.Clear();
                Console.WriteLine("Идёт сортировка, подождите...");
                InsertionSort(array);
                Console.WriteLine("♕ Ваш массив был сортирован по методу вставок ♕");
                PrintArrayFull(array);
                running = false;
            }
            else if (choosen == 3)
            {
                Console.Clear();
                Console.WriteLine("Идёт сравнение, подождите...");
                BubbleSort(array);
                PrintArrayFull(array);
                InsertionSort(array);
                PrintArrayFull(array);
                CompareSorts(array);
                running = false;
            }
        }
    }

    static bool ExitProgram()
    {
        while (true)
        {
            Console.Write("Вы действительно хотите выйти? (д/н): ");
            string strAnswer = Console.ReadLine();

            if (strAnswer == "д" || strAnswer == "Д")
                return true;
            if (strAnswer == "н" || strAnswer == "Н")
                return false;
        }
    }

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            int choosen = 1;
            bool choice = true;

            while (choice)
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("===== Меню =====");

                if (choosen == 1)
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine(" ▶ 1. Отгадай ответ ");
                    Console.ResetColor();
                }
                else Console.WriteLine("   1. Отгадай ответ ");

                if (choosen == 2)
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine(" ▶ 2. Об авторе ");
                    Console.ResetColor();
                }
                else Console.WriteLine("   2. Об авторе ");

                if (choosen == 3)
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine(" ▶ 3. Сортировка массива ");
                    Console.ResetColor();
                }
                else Console.WriteLine("   3. Сортировка массива ");

                if (choosen == 4)
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine(" ▶ 4. Выход ");
                    Console.ResetColor();
                }
                else Console.WriteLine("   4. Выход ");

                Console.WriteLine();
                Console.WriteLine(" ↑ ↓ — навигация, Enter — выбор");

                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                    choosen = (choosen > 1) ? choosen - 1 : 4;
                else if (key == ConsoleKey.DownArrow)
                    choosen = (choosen < 4) ? choosen + 1 : 1;
                else if (key == ConsoleKey.Enter)
                    choice = false;
            }

            if (choosen == 1)
            {
                Console.Clear();
                GuessGame();
                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
                Console.ReadKey(true);
            }
            else if (choosen == 2)
            {
                Console.Clear();
                AboutAutor();
                Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
                Console.ReadKey(true);
            }
            else if (choosen == 3)
            {
                Console.Clear();
                SortingArrays();
                Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
                Console.ReadKey(true);
            }
            else if (choosen == 4)
            {
                if (ExitProgram())
                    running = false;
            }
        }

        Console.WriteLine("Программа завершена.");
    }
}