using System.Text;
using Pract04.PriceComparison.Models;
using Pract04.PriceComparison.Services;
using Pract04.PriceComparison.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

PriceComparisonService service = new();
bool isRunning = true;

while (isRunning)
{
    ConsoleHelper.PrintHeader("ПОРІВНЯННЯ ЦІН В ІНТЕРНЕТ-МАГАЗИНАХ (.NET 10)");
    string status = service.HasLoadedOffers
        ? $"завантажено {service.TotalOffersCount} пропозицій"
        : "пропозиції ще не завантажено";
    Console.WriteLine($"Стан: {status}");
    Console.WriteLine(new string('-', 60));
    Console.WriteLine("1. Завантажити пропозиції (одночасно — Task.WhenAll, таймаут 1.5 с)");
    Console.WriteLine("2. Завантажити пропозиції (послідовно)");
    Console.WriteLine("3. Найдешевша пропозиція кожного товару");
    Console.WriteLine("4. Статистика за категоріями");
    Console.WriteLine("5. Пошук у ціновому діапазоні");
    Console.WriteLine("6. Список бажань (LINQ query-синтаксис + Join)");
    Console.WriteLine("7. Товари, наявні в усіх магазинах (бонус)");
    Console.WriteLine("8. Зберегти звіт (найдешевші пропозиції) у JSON-файл");
    Console.WriteLine("0. Вихід");
    Console.WriteLine(new string('-', 60));

    int choice = ConsoleHelper.ReadIntInRange("Оберіть пункт меню: ", 0, 8);

    switch (choice)
    {
        case 1:
            await HandleLoadAsync(service, concurrent: true);
            break;
        case 2:
            await HandleLoadAsync(service, concurrent: false);
            break;
        case 3:
            HandleShowCheapest(service);
            break;
        case 4:
            HandleShowCategoryStats(service);
            break;
        case 5:
            HandlePriceRangeSearch(service);
            break;
        case 6:
            HandleWishList(service);
            break;
        case 7:
            HandleAvailableInAllShops(service);
            break;
        case 8:
            await HandleSaveJsonAsync(service);
            break;
        case 0:
            ConsoleHelper.PrintSuccess("\nРоботу програми завершено. До побачення!");
            isRunning = false;
            break;
    }
}

static async Task HandleLoadAsync(PriceComparisonService service, bool concurrent)
{
    ConsoleHelper.PrintHeader(
        concurrent
            ? "ОДНОЧАСНЕ ЗАВАНТАЖЕННЯ ПРОПОЗИЦІЙ (Task.WhenAll)"
            : "ПОСЛІДОВНЕ ЗАВАНТАЖЕННЯ ПРОПОЗИЦІЙ");

    Console.WriteLine(
        concurrent
            ? "Опитування 3 магазинів одночасно (таймаут: 1,5 с)..."
            : "Опитування 3 магазинів по черзі...");

    // Бонус: таймаут 1.5 с застосовуємо до одночасного завантаження, а для послідовного
    // залишаємо довший ліміт (5 с), щоб коректно порівняти Stopwatch-час обох режимів.
    using CancellationTokenSource cts = new(
        concurrent ? TimeSpan.FromMilliseconds(1500) : TimeSpan.FromSeconds(5));

    try
    {
        LoadResult result = concurrent
            ? await service.LoadOffersConcurrentAsync(cts.Token)
            : await service.LoadOffersSequentialAsync(cts.Token);

        ConsoleHelper.PrintSuccess(
            $"\nГотово! Режим: {result.Mode}\n" +
            $"Опитано магазинів : {result.ShopsCount}\n" +
            $"Отримано записів  : {result.TotalOffers}\n" +
            $"Витрачено часу    : {result.Elapsed.TotalMilliseconds:F0} мс");

        if (service.LastConcurrentElapsed is TimeSpan conc && service.LastSequentialElapsed is TimeSpan seq)
        {
            double speedup = conc.TotalMilliseconds > 0
                ? seq.TotalMilliseconds / conc.TotalMilliseconds
                : 0;
            Console.WriteLine(new string('-', 52));
            Console.WriteLine(
                $"Порівняння: одночасно = {conc.TotalMilliseconds:F0} мс | " +
                $"послідовно = {seq.TotalMilliseconds:F0} мс | " +
                $"прискорення ≈ {speedup:F2}x");
        }
    }
    catch (OperationCanceledException)
    {
        ConsoleHelper.PrintError("Час очікування відповіді від магазинів вичерпано (таймаут 1,5 с).");
    }
}

static bool EnsureOffersLoaded(PriceComparisonService service)
{
    if (!service.HasLoadedOffers)
    {
        ConsoleHelper.PrintWarning("Пропозиції ще не завантажено. Спочатку виконайте пункт 1 або 2.");
        return false;
    }

    return true;
}

static void HandleShowCheapest(PriceComparisonService service)
{
    if (!EnsureOffersLoaded(service))
    {
        return;
    }

    ConsoleHelper.PrintHeader("НАЙДЕШЕВША ПРОПОЗИЦІЯ КОЖНОГО ТОВАРУ");
    List<CheapestOfferResult> results = service.GetCheapestOfferPerProduct();

    foreach (CheapestOfferResult item in results)
    {
        if (!item.IsAvailable)
        {
            ConsoleHelper.PrintWarning($"  • [{item.Category}] {item.Product} — {item.Status}");
            continue;
        }

        Console.WriteLine($"  • [{item.Category}] {item.Product} — {item.Price:F2} грн ({item.Shop})");
    }
}

static void HandleShowCategoryStats(PriceComparisonService service)
{
    if (!EnsureOffersLoaded(service))
    {
        return;
    }

    ConsoleHelper.PrintHeader("СТАТИСТИКА ЗА КАТЕГОРІЯМИ");
    List<CategoryStatistics> stats = service.GetCategoryStatistics();

    foreach (CategoryStatistics s in stats)
    {
        Console.WriteLine(
            $"  • {s.Category,-10} | пропозицій: {s.OffersCount} | " +
            $"мін: {s.MinPrice:F2} грн | сер: {s.AveragePrice:F2} грн | макс: {s.MaxPrice:F2} грн");
    }
}

static void HandlePriceRangeSearch(PriceComparisonService service)
{
    if (!EnsureOffersLoaded(service))
    {
        return;
    }

    ConsoleHelper.PrintHeader("ПОШУК У ЦІНОВОМУ ДІАПАЗОНІ");
    decimal minPrice = ConsoleHelper.ReadNonNegativeDecimal("Мінімальна ціна (грн): ");
    decimal maxPrice = ConsoleHelper.ReadNonNegativeDecimal("Максимальна ціна (грн): ");

    if (minPrice > maxPrice)
    {
        ConsoleHelper.PrintError("Мінімальна ціна не може бути більшою за максимальну.");
        return;
    }

    List<Offer> matches = service.SearchInPriceRange(minPrice, maxPrice);

    if (matches.Count == 0)
    {
        ConsoleHelper.PrintWarning($"Наявних товарів у діапазоні {minPrice:F2}–{maxPrice:F2} грн не знайдено.");
        return;
    }

    Console.WriteLine($"\nЗнайдено пропозицій ({matches.Count}):");
    foreach (Offer o in matches)
    {
        Console.WriteLine($"  • {o.Price,9:F2} грн | {o.Shop,-12} | [{o.Category}] {o.Product}");
    }
}

static void HandleWishList(PriceComparisonService service)
{
    if (!EnsureOffersLoaded(service))
    {
        return;
    }

    ConsoleHelper.PrintHeader("СПИСОК БАЖАНЬ (Join за назвою товару)");
    List<WishMatch> matches = service.GetWishListMatches();

    foreach (WishItem wish in service.GetWishList())
    {
        List<WishMatch> itemMatches = matches
            .Where(m => m.Product == wish.Product)
            .ToList();

        Console.WriteLine($"\n{wish.Product} (бажана ціна до {wish.MaxPrice:F2} грн):");
        if (itemMatches.Count == 0)
        {
            ConsoleHelper.PrintWarning("  Немає наявних пропозицій у межах бажаної ціни.");
            continue;
        }

        foreach (WishMatch m in itemMatches)
        {
            ConsoleHelper.PrintSuccess(
                $"  • {m.Shop,-12} — {m.OfferPrice:F2} грн (економія: {m.Savings:F2} грн)");
        }
    }
}

static void HandleAvailableInAllShops(PriceComparisonService service)
{
    if (!EnsureOffersLoaded(service))
    {
        return;
    }

    ConsoleHelper.PrintHeader("ТОВАРИ, НАЯВНІ В УСІХ МАГАЗИНАХ");
    List<string> products = service.GetProductsAvailableInAllShops();

    if (products.Count == 0)
    {
        ConsoleHelper.PrintWarning("Жодного товару немає в наявності в усіх магазинах одночасно.");
        return;
    }

    foreach (string product in products)
    {
        ConsoleHelper.PrintSuccess($"  • {product}");
    }
}

static async Task HandleSaveJsonAsync(PriceComparisonService service)
{
    if (!EnsureOffersLoaded(service))
    {
        return;
    }

    ConsoleHelper.PrintHeader("ЗБЕРЕЖЕННЯ ЗВІТУ У JSON");
    string path = ConsoleHelper.ReadStringOrDefault(
        "Шлях до файлу (Enter = cheapest-offers.json): ",
        "cheapest-offers.json");

    try
    {
        string savedPath = await service.SaveCheapestReportToJsonAsync(path);
        ConsoleHelper.PrintSuccess($"\nЗвіт успішно збережено у файл:\n  {savedPath}");
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
    {
        ConsoleHelper.PrintError($"Не вдалося записати JSON-файл «{path}»: {ex.Message}");
    }
}