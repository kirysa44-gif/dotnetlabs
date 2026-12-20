namespace Pract03.ShoppingCart.Models;

/// <summary>
/// Спільний інтерфейс для будь-яких позицій із назвою та ціною.
/// </summary>
public interface IPriced
{
    string Name { get; }
    decimal Price { get; }
}