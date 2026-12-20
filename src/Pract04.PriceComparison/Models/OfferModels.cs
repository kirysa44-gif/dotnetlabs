namespace Pract04.PriceComparison.Models;

/// <summary>
/// Пропозиція товару від конкретного магазину.
/// </summary>
public record Offer(
    string Shop,
    string Product,
    string Category,
    decimal Price,
    bool InStock);

/// <summary>
/// Позиція зі списку бажань покупця (для Join).
/// </summary>
public record WishItem(
    string Product,
    decimal MaxPrice);