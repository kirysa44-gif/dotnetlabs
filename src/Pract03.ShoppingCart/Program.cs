using System.Text;
using Pract03.ShoppingCart.Models;
using Pract03.ShoppingCart.Services;
using Pract03.ShoppingCart.UI;

const decimal FreeDeliveryThreshold = 1000m;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Словник промокодів: новий промокод додається одним рядком без змін у Cart<T>
Dictionary<string, Func<decimal, decimal>> promoCodes = new(StringComparer.OrdinalIgnoreCase)
{
    ["SALE10"] = total => total * 0.9m,
    ["MINUS100"] = total => Math.Max(total - 100m, 0m),
    ["BIG20"] = total => total >= 2000m ? total * 0.8m : total
};

Cart<Product> cart = new();
string? activePromoCode = null;

// Підписник №1: вивід нової суми до сплати
cart.TotalChanged += (_, e) =>
{
    Console.Write($"Сума: {e.NewTotal:F0} грн. ");
};

// Підписник №2: повідомлення про безкоштовну доставку (від 1000 грн)
cart.TotalChanged += (_, e) =>
{
    if (e.NewTotal >= FreeDeliveryThreshold)
    {
        ConsoleHelper.PrintSuccess("Доставка безкоштовна!");
    }
    else
    {
        decimal remaining = FreeDeliveryThreshold - e.NewTotal;
        ConsoleHelper.PrintWarning($"До безкоштовної доставки: {remaining:F0} грн");
    }
};

// Передзаповнені стартові товари (відтворюють приклад із методички)
Console.WriteLine("Початкове наповнення кошика:");
Console.Write("  + Навушники (800 грн) -> ");
cart.Add(new Product("Навушники", 800m));
Console.Write("  + Чохол (300 грн) -> ");
cart.Add(new Product("Чохол", 300m));

bool isRunning = true;

while (isRunning)
{
    ConsoleHelper.PrintHeader("КОШИК ІНТЕРНЕТ-МАГАЗИНУ (.NET 10)");
    string promoLabel = activePromoCode is null ? "немає" : activePromoCode;
    Console.WriteLine($"Товарів у кошику: {cart.Count} | Активний промокод: {promoLabel}");
    Console.WriteLine(new string('-', 52));
    Console.WriteLine("1. Додати товар");
    Console.WriteLine("2. Прибрати товар");
    Console.WriteLine("3. Показати кошик");
    Console.WriteLine("4. Ввести промокод (SALE10, MINUS100, BIG20)");
    Console.WriteLine("5. Скасувати промокод");
    Console.WriteLine("6. Застосувати власний % знижки (замикання)");
    Console.WriteLine("7. Демонстрація Cart<Ticket> (другий тип)");
    Console.WriteLine("0. Вихід");
    Console.WriteLine(new string('-', 52));

    int choice = ConsoleHelper.ReadIntInRange("Оберіть пункт меню: ", 0, 7);

    switch (choice)
    {
        case 1:
            HandleAddProduct(cart);
            break;
        case 2:
            HandleRemoveProduct(cart);
            break;
        case 3:
            HandleShowCart(cart, activePromoCode);
            break;
        case 4:
            activePromoCode = HandleApplyPromoCode(cart, promoCodes, activePromoCode);
            break;
        case 5:
            HandleCancelPromoCode(cart, ref activePromoCode);
            break;
        case 6:
            activePromoCode = HandleCustomPercentDiscount(cart);
            break;
        case 7:
            RunTicketCartDemo();
            break;
        case 0:
            ConsoleHelper.PrintSuccess("\nРоботу програми завершено. До побачення!");
            isRunning = false;
            break;
    }
}

static void HandleAddProduct(Cart<Product> cart)
{
    ConsoleHelper.PrintHeader("ДОДАВАННЯ ТОВАРУ");

    string name = ConsoleHelper.ReadNonEmptyString("Назва товару: ");
    decimal price = ConsoleHelper.ReadPositiveDecimal("Ціна (грн): ");

    try
    {
        Product product = new(name, price);
        Console.WriteLine($"\n> Додати: {product.Name}, {product.Price:F0} грн");
        cart.Add(product);
    }
    catch (ArgumentException ex)
    {
        ConsoleHelper.PrintError(ex.Message);
    }
}

static void HandleRemoveProduct(Cart<Product> cart)
{
    ConsoleHelper.PrintHeader("ВИДАЛЕННЯ ТОВАРУ");

    if (cart.Count == 0)
    {
        ConsoleHelper.PrintWarning("Кошик уже порожній.");
        return;
    }

    string name = ConsoleHelper.ReadNonEmptyString("Введіть назву товару для видалення: ");
    Console.WriteLine($"\n> Прибрати: {name}");

    if (!cart.Remove(name))
    {
        ConsoleHelper.PrintError($"Товар «{name}» не знайдено в кошику.");
    }
}

static void HandleShowCart(Cart<Product> cart, string? activePromoCode)
{
    ConsoleHelper.PrintHeader("ВМІСТ КОШИКА");

    if (cart.Count == 0)
    {
        ConsoleHelper.PrintWarning("Кошик порожній. Сума до сплати: 0 грн.");
        return;
    }

    int index = 1;
    cart.ForEach(item =>
    {
        Console.WriteLine($"  {index,2}. {item.Name} — {item.Price:F2} грн");
        index++;
    });

    decimal subtotal = cart.GetSubtotal();
    decimal total = cart.GetTotal();

    Console.WriteLine(new string('-', 42));
    Console.WriteLine($"Сума без знижки : {subtotal:F2} грн");
    if (activePromoCode is not null)
    {
        Console.WriteLine($"Промокод        : {activePromoCode} (знижка: {subtotal - total:F2} грн)");
    }

    ConsoleHelper.PrintSuccess($"До сплати       : {total:F2} грн");
}

static string? HandleApplyPromoCode(
    Cart<Product> cart,
    Dictionary<string, Func<decimal, decimal>> promoCodes,
    string? currentCode)
{
    ConsoleHelper.PrintHeader("ЗАСТОСУВАННЯ ПРОМОКОДУ");
    Console.WriteLine("Доступні промокоди:");
    Console.WriteLine("  • SALE10   — знижка 10%");
    Console.WriteLine("  • MINUS100 — мінус 100 грн");
    Console.WriteLine("  • BIG20    — знижка 20% на суму від 2000 грн");

    string code = ConsoleHelper.ReadNonEmptyString("\nВведіть промокод: ").ToUpperInvariant();

    if (!promoCodes.TryGetValue(code, out Func<decimal, decimal>? rule))
    {
        ConsoleHelper.PrintError($"Невідомий промокод «{code}». Поточну знижку залишено без змін.");
        return currentCode;
    }

    Console.WriteLine($"\n> Промокод: {code}");
    cart.SetDiscount(rule);
    return code;
}

static void HandleCancelPromoCode(Cart<Product> cart, ref string? activePromoCode)
{
    ConsoleHelper.PrintHeader("СКАСУВАННЯ ПРОМОКОДУ");

    if (activePromoCode is null)
    {
        ConsoleHelper.PrintWarning("Жодного активного промокоду зараз немає.");
        return;
    }

    activePromoCode = null;
    Console.WriteLine("> Промокод скасовано");
    cart.SetDiscount(null);
}

static string HandleCustomPercentDiscount(Cart<Product> cart)
{
    ConsoleHelper.PrintHeader("ВЛАСНИЙ ВІДСОТОК ЗНИЖКИ (ЗАМИКАННЯ)");
    int percent = ConsoleHelper.ReadIntInRange("Введіть відсоток знижки (1-90): ", 1, 90);

    // Замикання: лямбда захоплює змінну percent із зовнішньої області видимості
    Func<decimal, decimal> customDiscount = total => total * (100m - percent) / 100m;

    Console.WriteLine($"\n> Власна знижка: -{percent}%");
    cart.SetDiscount(customDiscount);
    return $"CUSTOM-{percent}%";
}

static void RunTicketCartDemo()
{
    ConsoleHelper.PrintHeader("ДЕМОНСТРАЦІЯ Cart<Ticket> (ДРУГИЙ ТИП)");

    Cart<Ticket> ticketCart = new();
    ticketCart.TotalChanged += (_, e) =>
    {
        ConsoleHelper.PrintSuccess($"[Кошик квитків] Сума змінилася: {e.OldTotal:F2} грн -> {e.NewTotal:F2} грн");
    };

    ticketCart.Add(new Ticket("Концерт у філармонії", 550m, DateTime.Today.AddDays(7)));
    ticketCart.Add(new Ticket("IT-конференція", 1200m, DateTime.Today.AddDays(21)));
    ticketCart.SetDiscount(total => total * 0.85m);

    Console.WriteLine("\nКвитки у кошику (зі знижкою 15%):");
    ticketCart.ForEach(t =>
    {
        Console.WriteLine($"  • {t.Name} ({t.EventDate:dd.MM.yyyy}) — {t.Price:F2} грн");
    });

    Console.WriteLine($"Разом до сплати: {ticketCart.GetTotal():F2} грн");
}