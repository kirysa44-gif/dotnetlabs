namespace Pract03.ShoppingCart.Events;

/// <summary>
/// Аргументи події зміни суми кошика (зберігає стару та нову суму).
/// </summary>
public class TotalChangedEventArgs : EventArgs
{
    public decimal OldTotal { get; }
    public decimal NewTotal { get; }

    public TotalChangedEventArgs(decimal oldTotal, decimal newTotal)
    {
        OldTotal = oldTotal;
        NewTotal = newTotal;
    }
}