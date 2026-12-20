namespace Pract03.ShoppingCart.Models;

/// <summary>
/// Квиток на подію (другий тип для демонстрації Cart&lt;Ticket&gt;).
/// </summary>
public class Ticket : IPriced
{
    public string Name { get; }
    public decimal Price { get; }
    public DateTime EventDate { get; }

    public Ticket(string name, decimal price, DateTime eventDate)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Назва події не може бути порожньою.", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                price,
                "Вартість квитка має бути більшою за 0 грн.");
        }

        Name = name.Trim();
        Price = price;
        EventDate = eventDate;
    }
}