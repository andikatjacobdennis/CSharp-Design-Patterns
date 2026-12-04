// LoggedPrices.cs: a decorator that logs every lookup
class LoggedPrices(IPriceService inner) : IPriceService
{
    public decimal GetPrice(string sku)
    {
        decimal price = inner.GetPrice(sku);
        Console.WriteLine($"  [log] {sku} = {price:0.00}");
        return price;
    }
}

