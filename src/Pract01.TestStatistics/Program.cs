using System.Text;
using Pract01.TestStatistics.Models;
using Pract01.TestStatistics.Services;
using Pract01.TestStatistics.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

TestStatisticsService statisticsService = new();
bool isRunning = true;

while (isRunning)
{
    ConsoleHelper.PrintHeader("СТАТИСТИКА РЕЗУЛЬТАТІВ ТЕСТУВАННЯ (.NET 10)");
    Console.WriteLine("1. Переглянути всі результати тестування");
    Console.WriteLine("2. Розрахувати статистику (середній бал, min/max, успішність)");
    Console.WriteLine("3. Додати новий результат тестування");
    Console.WriteLine("4. Додати групу результатів (масив балів)");
    Console.WriteLine("5. Відфільтрувати результати за мінімальним порогом");
    Console.WriteLine("6. Очистити список результатів (перевірка порожнього масиву)");
    Console.WriteLine("7. Відновити початковий набір результатів");
    Console.WriteLine("0. Вихід");
    Console.WriteLine(new string('-', 58));

    int choice = ConsoleHelper.ReadIntInRange("Оберіть пункт меню: ", 0, 7);

    Action action = choice switch
    {
        1 => () => ShowAllScores(statisticsService),
        2 => () => ShowStatisticsReport(statisticsService),
        3 => () => AddSingleScore(statisticsService),
        4 => () => AddBatchScores(statisticsService),
        5 => () => FilterScores(statisticsService),
        6 => () =>
        {
            statisticsService.ClearScores();
            ConsoleHelper.PrintWarning("Список результатів очищено.");
        },
        7 => () =>
        {
            statisticsService.ResetToDefault();
            ConsoleHelper.PrintSuccess("Початковий набір результатів відновлено.");
        },
        0 => () =>
        {
            ConsoleHelper.PrintSuccess("\nРоботу програми завершено. До побачення!");
            isRunning = false;
        },
        _ => () => ConsoleHelper.PrintError("Невідомий пункт меню.")
    };

    action.Invoke();
}

static void ShowAllScores(TestStatisticsService service)
{
    ConsoleHelper.PrintHeader("СПИСОК РЕЗУЛЬТАТІВ ТЕСТУВАННЯ");
    IReadOnlyList<int> scores = service.GetScores();

    if (scores.Count == 0)
    {
        ConsoleHelper.PrintWarning("Список результатів порожній. Додайте бали через меню (пункт 3 або 4).");
        return;
    }

    for (int i = 0; i < scores.Count; i++)
    {
        int score = scores[i];
        string status = score >= TestStatisticsService.PassingThreshold ? "Склав" : "Не склав";
        Console.WriteLine($"  Студент #{i + 1,2}: {score,3} балів — {TestStatisticsService.GetGradeLabel(score)} [{status}]");
    }
}

static void ShowStatisticsReport(TestStatisticsService service)
{
    ConsoleHelper.PrintHeader("ЗВЕДЕНА СТАТИСТИКА ТЕСТУВАННЯ");
    TestStatisticsReport? report = service.CalculateReport();

    // Граничний випадок: порожній список результатів (захист від ділення на 0)
    if (report is null)
    {
        ConsoleHelper.PrintWarning("Неможливо розрахувати статистику: список результатів порожній.");
        return;
    }

    TestStatisticsReport r = report.Value;
    Console.WriteLine($"Усього робіт перевірено : {r.TotalCount}");
    Console.WriteLine($"Середній бал групи      : {r.AverageScore:F2}");
    Console.WriteLine($"Мінімальний бал         : {r.MinScore}");
    Console.WriteLine($"Максимальний бал        : {r.MaxScore}");
    Console.WriteLine($"Успішність (>= {TestStatisticsService.PassingThreshold} балів): {r.PassedCount} склали / {r.FailedCount} не склали ({r.PassRatePercent:F1}%)");
    Console.WriteLine(new string('-', 46));
    Console.WriteLine("Розподіл за оцінками:");
    Console.WriteLine($"  • Відмінно (90–100)    : {r.ExcellentCount}");
    Console.WriteLine($"  • Добре (75–89)        : {r.GoodCount}");
    Console.WriteLine($"  • Задовільно (60–74)   : {r.SatisfactoryCount}");
    Console.WriteLine($"  • Незадовільно (0–59)  : {r.UnsatisfactoryCount}");
}

static void AddSingleScore(TestStatisticsService service)
{
    int score = ConsoleHelper.ReadInt("Введіть отриманий бал (0–100): ");

    if (service.TryAddScore(score, out string? error))
    {
        ConsoleHelper.PrintSuccess($"Результат {score} балів ({TestStatisticsService.GetGradeLabel(score)}) успішно додано.");
    }
    else
    {
        ConsoleHelper.PrintError(error ?? "Некоректний бал.");
    }
}

static void AddBatchScores(TestStatisticsService service)
{
    int[] entered = ConsoleHelper.ReadIntArray("Введіть бали через пробіл (у діапазоні 0–100): ");
    int added = service.AddBatchScores(entered);
    int skipped = entered.Length - added;

    ConsoleHelper.PrintSuccess($"Додано коректних результатів: {added}.");
    if (skipped > 0)
    {
        ConsoleHelper.PrintWarning($"Пропущено некоректних значень поза межами [0; 100]: {skipped}.");
    }
}

static void FilterScores(TestStatisticsService service)
{
    if (service.GetScores().Count == 0)
    {
        ConsoleHelper.PrintWarning("Список результатів порожній.");
        return;
    }

    int threshold = ConsoleHelper.ReadIntInRange("Введіть мінімальний поріг балів для фільтрації (0–100): ", 0, 100);
    int[] filtered = service.GetFilteredScores(threshold);

    if (filtered.Length == 0)
    {
        ConsoleHelper.PrintWarning($"Немає результатів, більших або рівних {threshold} балам.");
        return;
    }

    ConsoleHelper.PrintSuccess($"\nРезультати >= {threshold} балів (відсортовано за спаданням): {string.Join(", ", filtered)}");
}