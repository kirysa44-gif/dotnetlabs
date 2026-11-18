namespace Pract01.TestStatistics.UI;

/// <summary>
/// Допоміжні методи консольного вводу/виводу з перевіркою через TryParse.
/// </summary>
public static class ConsoleHelper
{
    public static void PrintHeader(string title)
    {
        string border = new('=', title.Length + 8);
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(border);
        Console.WriteLine($"    {title}");
        Console.WriteLine(border);
        Console.ResetColor();
    }

    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PrintWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[Помилка] {message}");
        Console.ResetColor();
    }

    public static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input?.Trim(), out int value) && value >= min && value <= max)
            {
                return value;
            }

            PrintError($"Введіть ціле число від {min} до {max}.");
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input?.Trim(), out int value))
            {
                return value;
            }

            PrintError("Некоректне ціле число. Спробуйте ще раз.");
        }
    }

    public static int[] ReadIntArray(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                PrintError("Рядок не може бути порожнім. Введіть числа через пробіл.");
                continue;
            }

            string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int[] values = new int[tokens.Length];
            bool allValid = true;

            for (int i = 0; i < tokens.Length; i++)
            {
                if (!int.TryParse(tokens[i].Trim(), out int parsed))
                {
                    PrintError($"Елемент «{tokens[i]}» не є цілим числом.");
                    allValid = false;
                    break;
                }

                values[i] = parsed;
            }

            if (allValid)
            {
                return values;
            }
        }
    }
}