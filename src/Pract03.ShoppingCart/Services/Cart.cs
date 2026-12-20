using Pract03.ShoppingCart.Events;
using Pract03.ShoppingCart.Models;

namespace Pract03.ShoppingCart.Services;

/// <summary>
/// Узагальнений кошик інтернет-магазину з підтримкою знижки-делегата та події зміни суми.
/// </summary>
public class Cart<T> where T : IPriced
{
    private readonly List<T> _items = [];
    private Func<decimal, decimal>? _discount;

    /// <summary>
    /// Подія, що виникає після зміни суми кошика в Add, Remove або SetDiscount.
    /// </summary>
    public event EventHandler<TotalChangedEventArgs>? TotalChanged;

    public int Count => _items.Count;

    /// <summary>
    /// Додає елемент у кошик і спричиняє подію TotalChanged.
    /// </summary>
    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);

        decimal oldTotal = GetTotal();
        _items.Add(item);
        decimal newTotal = GetTotal();

        OnTotalChanged(new TotalChangedEventArgs(oldTotal, newTotal));
    }

    /// <summary>
    /// Видаляє перший знайдений елемент за назвою (без урахування регістру).
    /// </summary>
    public bool Remove(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        string target = name.Trim();
        int index = _items.FindIndex(item =>
            string.Equals(item.Name, target, StringComparison.OrdinalIgnoreCase));

        if (index < 0)
        {
            return false;
        }

        decimal oldTotal = GetTotal();
        _items.RemoveAt(index);
        decimal newTotal = GetTotal();

        OnTotalChanged(new TotalChangedEventArgs(oldTotal, newTotal));
        return true;
    }

    /// <summary>
    /// Повертає базову суму всіх елементів без урахування знижки.
    /// </summary>
    public decimal GetSubtotal()
    {
        decimal subtotal = 0m;
        foreach (T item in _items)
        {
            subtotal += item.Price;
        }

        return subtotal;
    }

    /// <summary>
    /// Повертає фінальну суму до сплати з урахуванням активної знижки.
    /// </summary>
    public decimal GetTotal()
    {
        decimal subtotal = GetSubtotal();
        return _discount is not null ? _discount(subtotal) : subtotal;
    }

    /// <summary>
    /// Виконує передану дію для кожного елемента в кошику.
    /// </summary>
    public void ForEach(Action<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        foreach (T item in _items)
        {
            action(item);
        }
    }

    /// <summary>
    /// Задає правило знижки або скасовує його (null).
    /// </summary>
    public void SetDiscount(Func<decimal, decimal>? discount)
    {
        decimal oldTotal = GetTotal();
        _discount = discount;
        decimal newTotal = GetTotal();

        OnTotalChanged(new TotalChangedEventArgs(oldTotal, newTotal));
    }

    /// <summary>
    /// Захищений метод виклику події зміни суми.
    /// </summary>
    protected virtual void OnTotalChanged(TotalChangedEventArgs e)
    {
        TotalChanged?.Invoke(this, e);
    }
}