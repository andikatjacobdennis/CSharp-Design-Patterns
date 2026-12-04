// PriceService.cs: prices, with caching built in
class PriceService
{
    private readonly Dictionary<string, decimal> _cache = [];
    private int _calls;

    public decimal GetPrice(string sku, bool useCache = true)
    {
        if (useCache && _cache.TryGetValue(sku, out var cached))
            return cached;

        _calls++;
        Console.WriteLine($"  (asked the supplier for {sku})");
        decimal price = 10m + _calls; // pretend the supplier's price changes between calls
        _cache[sku] = price;
        return price;
    }
}

