using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using Pract04.PriceComparison.Models;

namespace Pract04.PriceComparison.Services;

/// <summary>
/// Сервіс асинхронного збору пропозицій, LINQ-аналізу цін та експорту звіту у JSON.
/// </summary>
public sealed class PriceComparisonService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    // Конфігурація асинхронних джерел (затримки підібрано так, щоб Task.WhenAll вкладався у таймаут 1.5 с,
    // а послідовне завантаження помітно перевищувало його для демонстрації різниці)
    private static readonly (string Name, int DelayMs)[] Shops =
    [
        ("ТехноМаркет", 600),
        ("ЦифраПлюс", 950),
        ("Електросвіт", 750)
    ];

    // Друга колекція (список бажань покупця) для Join
    private readonly List<WishItem> _wishList =
    [
        new("Ноутбук Lenovo IdeaPad 5", 26000m),
        new("Смартфон Samsung Galaxy A55", 17000m),
        new("Навушники Sony WH-CH720N", 4500m),
        new("Ігрова миша Logitech G102", 1200m),
        new("Планшет Xiaomi Pad 6", 15000m)
    ];

    private readonly List<Offer> _offers = [];

    public bool HasLoadedOffers { get; private set; }
    public int TotalOffersCount => _offers.Count;
    public TimeSpan? LastConcurrentElapsed { get; private set; }
    public TimeSpan? LastSequentialElapsed { get; private set; }

    public IReadOnlyList<WishItem> GetWishList() => _wishList;

    /// <summary>
    /// Імітує асинхронне отримання прайс-листа конкретного магазину.
    /// </summary>
    public async Task<List<Offer>> LoadOffersAsync(
        string shop,
        int delayMs,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(delayMs, cancellationToken);

        // 3 категорії: «Ноутбуки», «Смартфони», «Аксесуари»
        // Граничний випадок: «Навушники Sony WH-CH720N» мають InStock = false у всіх 3 магазинах.
        return shop switch
        {
            "ТехноМаркет" =>
            [
                new(shop, "Ноутбук Lenovo IdeaPad 5",     "Ноутбуки",  25999m, true),
                new(shop, "Ноутбук ASUS VivoBook 15",     "Ноутбуки",  23499m, true),
                new(shop, "Ноутбук HP Pavilion 15",       "Ноутбуки",  28900m, false),
                new(shop, "Смартфон Samsung Galaxy A55",  "Смартфони", 16899m, true),
                new(shop, "Смартфон iPhone 15",           "Смартфони", 36999m, true),
                new(shop, "Смартфон Xiaomi Redmi Note 13","Смартфони",  8999m, true),
                new(shop, "Ігрова миша Logitech G102",    "Аксесуари",  1199m, true),
                new(shop, "Клавіатура Keychron K2",       "Аксесуари",  3899m, false),
                new(shop, "Навушники Sony WH-CH720N",     "Аксесуари",  4299m, false)
            ],
            "ЦифраПлюс" =>
            [
                new(shop, "Ноутбук Lenovo IdeaPad 5",     "Ноутбуки",  25499m, true),
                new(shop, "Ноутбук ASUS VivoBook 15",     "Ноутбуки",  24100m, false),
                new(shop, "Ноутбук HP Pavilion 15",       "Ноутбуки",  27999m, true),
                new(shop, "Смартфон Samsung Galaxy A55",  "Смартфони", 17499m, true),
                new(shop, "Смартфон iPhone 15",           "Смартфони", 35999m, true),
                new(shop, "Смартфон Xiaomi Redmi Note 13","Смартфони",  8799m, false),
                new(shop, "Ігрова миша Logitech G102",    "Аксесуари",  1099m, true),
                new(shop, "Клавіатура Keychron K2",       "Аксесуари",  3699m, true),
                new(shop, "Навушники Sony WH-CH720N",     "Аксесуари",  4199m, false)
            ],
            "Електросвіт" =>
            [
                new(shop, "Ноутбук Lenovo IdeaPad 5",     "Ноутбуки",  26300m, true),
                new(shop, "Ноутбук ASUS VivoBook 15",     "Ноутбуки",  22999m, true),
                new(shop, "Ноутбук HP Pavilion 15",       "Ноутбуки",  28499m, true),
                new(shop, "Смартфон Samsung Galaxy A55",  "Смартфони", 16599m, true),
                new(shop, "Смартфон iPhone 15",           "Смартфони", 36499m, false),
                new(shop, "Смартфон Xiaomi Redmi Note 13","Смартфони",  8599m, true),
                new(shop, "Ігрова миша Logitech G102",    "Аксесуари",  1099m, true),
                new(shop, "Клавіатура Keychron K2",       "Аксесуари",  3799m, true),
                new(shop, "Навушники Sony WH-CH720N",     "Аксесуари",  4350m, false)
            ],
            _ => []
        };
    }

    /// <summary>
    /// Одночасне завантаження пропозицій з усіх магазинів через Task.WhenAll.
    /// </summary>
    public async Task<LoadResult> LoadOffersConcurrentAsync(CancellationToken cancellationToken = default)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        List<Task<List<Offer>>> tasks = [];

        foreach (var (name, delayMs) in Shops)
        {
            tasks.Add(LoadOffersAsync(name, delayMs, cancellationToken));
        }

        List<Offer>[] results = await Task.WhenAll(tasks);
        stopwatch.Stop();

        _offers.Clear();
        foreach (List<Offer> batch in results)
        {
            _offers.AddRange(batch);
        }

        HasLoadedOffers = true;
        LastConcurrentElapsed = stopwatch.Elapsed;
        return new LoadResult("Одночасне (Task.WhenAll)", Shops.Length, _offers.Count, stopwatch.Elapsed);
    }

    /// <summary>
    /// Послідовне завантаження пропозицій магазин за магазином.
    /// </summary>
    public async Task<LoadResult> LoadOffersSequentialAsync(CancellationToken cancellationToken = default)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        List<Offer> collected = [];

        foreach (var (name, delayMs) in Shops)
        {
            List<Offer> batch = await LoadOffersAsync(name, delayMs, cancellationToken);
            collected.AddRange(batch);
        }

        stopwatch.Stop();

        _offers.Clear();
        _offers.AddRange(collected);

        HasLoadedOffers = true;
        LastSequentialElapsed = stopwatch.Elapsed;
        return new LoadResult("Послідовне (await у циклі)", Shops.Length, _offers.Count, stopwatch.Elapsed);
    }

    /// <summary>
    /// LINQ №1: найдешевша наявна пропозиція кожного товару (з безпечною обробкою відсутності в усіх магазинах).
    /// </summary>
    public List<CheapestOfferResult> GetCheapestOfferPerProduct()
    {
        return _offers
            .GroupBy(o => o.Product)
            .OrderBy(g => g.Key)
            .Select(group =>
            {
                string category = group.First().Category;

                // Граничний випадок: товар відсутній у всіх магазинах (InStock == false скрізь)
                if (!group.Any(o => o.InStock))
                {
                    return new CheapestOfferResult(
                        Product: group.Key,
                        Category: category,
                        IsAvailable: false,
                        Shop: null,
                        Price: null,
                        Status: "немає в наявності");
                }

                Offer? cheapest = group
                    .Where(o => o.InStock)
                    .MinBy(o => o.Price);

                if (cheapest is null)
                {
                    return new CheapestOfferResult(
                        Product: group.Key,
                        Category: category,
                        IsAvailable: false,
                        Shop: null,
                        Price: null,
                        Status: "немає в наявності");
                }

                return new CheapestOfferResult(
                    Product: group.Key,
                    Category: category,
                    IsAvailable: true,
                    Shop: cheapest.Shop,
                    Price: cheapest.Price,
                    Status: "в наявності");
            })
            .ToList();
    }

    /// <summary>
    /// LINQ №2: статистика пропозицій за категоріями (кількість, мінімальна, середня, максимальна ціна).
    /// </summary>
    public List<CategoryStatistics> GetCategoryStatistics()
    {
        return _offers
            .GroupBy(o => o.Category)
            .OrderBy(g => g.Key)
            .Select(group => new CategoryStatistics(
                Category: group.Key,
                OffersCount: group.Count(),
                MinPrice: group.Min(o => o.Price),
                AveragePrice: Math.Round(group.Average(o => o.Price), 2),
                MaxPrice: group.Max(o => o.Price)))
            .ToList();
    }

    /// <summary>
    /// LINQ №3: наявні пропозиції у заданому ціновому діапазоні, відсортовані за ціною та магазином.
    /// </summary>
    public List<Offer> SearchInPriceRange(decimal minPrice, decimal maxPrice)
    {
        return _offers
            .Where(o => o.InStock && o.Price >= minPrice && o.Price <= maxPrice)
            .OrderBy(o => o.Price)
            .ThenBy(o => o.Shop)
            .ToList();
    }

    /// <summary>
    /// LINQ №4 (query-синтаксис із Join): наявні пропозиції зі списку бажань, що не перевищують бажану ціну.
    /// </summary>
    public List<WishMatch> GetWishListMatches()
    {
        var query =
            from wish in _wishList
            join offer in _offers on wish.Product equals offer.Product
            where offer.InStock && offer.Price <= wish.MaxPrice
            orderby wish.Product ascending, offer.Price ascending, offer.Shop ascending
            select new WishMatch(
                Product: wish.Product,
                DesiredMaxPrice: wish.MaxPrice,
                Shop: offer.Shop,
                OfferPrice: offer.Price,
                Savings: wish.MaxPrice - offer.Price);

        return query.ToList();
    }

    /// <summary>
    /// Бонусний запит LINQ: товари, які є в наявності в усіх магазинах одночасно.
    /// </summary>
    public List<string> GetProductsAvailableInAllShops()
    {
        int totalShops = Shops.Length;

        return _offers
            .Where(o => o.InStock)
            .GroupBy(o => o.Product)
            .Where(group => group.Select(o => o.Shop).Distinct().Count() == totalShops)
            .OrderBy(group => group.Key)
            .Select(group => group.Key)
            .ToList();
    }

    /// <summary>
    /// Асинхронно зберігає звіт (найдешевша пропозиція кожного товару) у JSON-файл.
    /// </summary>
    public async Task<string> SaveCheapestReportToJsonAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        List<CheapestOfferResult> items = GetCheapestOfferPerProduct();
        CheapestOffersReportFile report = new(
            GeneratedAt: DateTime.Now,
            TotalProducts: items.Count,
            AvailableProducts: items.Count(i => i.IsAvailable),
            Items: items);

        string fullPath = Path.GetFullPath(filePath);

        await using FileStream stream = new(
            fullPath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 4096,
            useAsync: true);

        await JsonSerializer.SerializeAsync(stream, report, JsonOptions, cancellationToken);
        return fullPath;
    }
}
