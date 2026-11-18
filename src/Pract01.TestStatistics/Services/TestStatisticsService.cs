using Pract01.TestStatistics.Models;

namespace Pract01.TestStatistics.Services;

/// <summary>
/// Сервіс обробки та статистичного аналізу балів тестування (шкала 0–100).
/// </summary>
public sealed class TestStatisticsService
{
    public const int MinAllowedScore = 0;
    public const int MaxAllowedScore = 100;
    public const int PassingThreshold = 60;

    // Передзаповнений набір даних для швидкого тестування
    private static readonly int[] DefaultInitialScores = [95, 82, 74, 60, 48, 88, 91, 55, 67, 79];

    private readonly List<int> _scores = [.. DefaultInitialScores];

    public IReadOnlyList<int> GetScores() => _scores;

    public bool TryAddScore(int score, out string? errorMessage)
    {
        if (score < MinAllowedScore || score > MaxAllowedScore)
        {
            errorMessage = $"Бал має бути в діапазоні від {MinAllowedScore} до {MaxAllowedScore} (передано: {score}).";
            return false;
        }

        _scores.Add(score);
        errorMessage = null;
        return true;
    }

    public int AddBatchScores(int[] newScores)
    {
        int addedCount = 0;

        foreach (int score in newScores)
        {
            if (score is >= MinAllowedScore and <= MaxAllowedScore)
            {
                _scores.Add(score);
                addedCount++;
            }
        }

        return addedCount;
    }

    public void ClearScores() => _scores.Clear();

    public void ResetToDefault()
    {
        _scores.Clear();
        _scores.AddRange(DefaultInitialScores);
    }

    /// <summary>
    /// Обчислює повну статистику по поточному списку результатів.
    /// Повертає null, якщо список порожній (граничний випадок).
    /// </summary>
    public TestStatisticsReport? CalculateReport()
    {
        if (_scores.Count == 0)
        {
            return null;
        }

        int sum = 0;
        int min = _scores[0];
        int max = _scores[0];
        int passed = 0;
        int excellent = 0;      // 90–100
        int good = 0;           // 75–89
        int satisfactory = 0;   // 60–74
        int unsatisfactory = 0; // 0–59

        foreach (int score in _scores)
        {
            sum += score;

            if (score < min)
            {
                min = score;
            }

            if (score > max)
            {
                max = score;
            }

            if (score >= PassingThreshold)
            {
                passed++;
            }

            switch (score)
            {
                case >= 90:
                    excellent++;
                    break;
                case >= 75:
                    good++;
                    break;
                case >= 60:
                    satisfactory++;
                    break;
                default:
                    unsatisfactory++;
                    break;
            }
        }

        int total = _scores.Count;
        int failed = total - passed;
        double average = (double)sum / total;
        double passRate = (double)passed / total * 100.0;

        return new TestStatisticsReport(
            TotalCount: total,
            AverageScore: average,
            MinScore: min,
            MaxScore: max,
            PassedCount: passed,
            FailedCount: failed,
            PassRatePercent: passRate,
            ExcellentCount: excellent,
            GoodCount: good,
            SatisfactoryCount: satisfactory,
            UnsatisfactoryCount: unsatisfactory);
    }

    public int[] GetFilteredScores(int minThreshold)
    {
        List<int> filtered = [];

        foreach (int score in _scores)
        {
            if (score >= minThreshold)
            {
                filtered.Add(score);
            }
        }

        filtered.Sort();
        filtered.Reverse();
        return [.. filtered];
    }

    public static string GetGradeLabel(int score) => score switch
    {
        >= 90 => "Відмінно (A)",
        >= 82 => "Добре (B)",
        >= 75 => "Добре (C)",
        >= 67 => "Задовільно (D)",
        >= 60 => "Задовільно (E)",
        _ => "Незадовільно (FX/F)"
    };
}