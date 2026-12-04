// CachedPrices.cs: a decorator that remembers prices
class CachedPrices(IPriceService inner) : IPriceService
{
    private readonly Dictionary<string, decimal> _cache = [];

    public decimal GetPrice(string sku)
    {
        if (!_cache.TryGetValue(sku, out var price))
        {
            price = inner.GetPrice(sku);
            _cache[sku] = price;
        }
        return price;
    }
}

