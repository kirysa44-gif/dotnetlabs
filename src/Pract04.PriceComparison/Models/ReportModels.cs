namespace Pract04.PriceComparison.Models;

/// <summary>
/// Найдешевша наявна пропозиція товару (або позначка "немає в наявності").
/// </summary>
public record CheapestOfferResult(
    string Product,
    string Category,
    bool IsAvailable,
    string? Shop,
    decimal? Price,
    string Status);

/// <summary>
/// Статистика пропозицій за категорією.
/// </summary>
public record CategoryStatistics(
    string Category,
    int OffersCount,
    decimal MinPrice,
    decimal AveragePrice,
    decimal MaxPrice);

/// <summary>
/// Збіг позиції зі списку бажань із вигідною пропозицією магазину.
/// </summary>
public record WishMatch(
    string Product,
    decimal DesiredMaxPrice,
    string Shop,
    decimal OfferPrice,
    decimal Savings);

/// <summary>
/// Метрики виконаного завантаження пропозицій.
/// </summary>
public record LoadResult(
    string Mode,
    int ShopsCount,
    int TotalOffers,
    TimeSpan Elapsed);

/// <summary>
/// Структура JSON-звіту (найдешевша пропозиція кожного товару).
/// </summary>
public record CheapestOffersReportFile(
    DateTime GeneratedAt,
    int TotalProducts,
    int AvailableProducts,
    IReadOnlyList<CheapestOfferResult> Items);