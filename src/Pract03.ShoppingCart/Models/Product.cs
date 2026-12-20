namespace Pract03.ShoppingCart.Models;

/// <summary>
/// Товар інтернет-магазину.
/// </summary>
public class Product : IPriced
{
    public string Name { get; }
    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Назва товару не може бути порожньою.", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                price,
                "Ціна товару має бути більшою за 0 грн.");
        }

        Name = name.Trim();
        Price = price;
    }
}