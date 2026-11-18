namespace Pract01.TestStatistics.Models;

/// <summary>
/// Агрегований звіт зі статистичними показниками результатів тестування.
/// </summary>
public readonly record struct TestStatisticsReport(
    int TotalCount,
    double AverageScore,
    int MinScore,
    int MaxScore,
    int PassedCount,
    int FailedCount,
    double PassRatePercent,
    int ExcellentCount,
    int GoodCount,
    int SatisfactoryCount,
    int UnsatisfactoryCount);