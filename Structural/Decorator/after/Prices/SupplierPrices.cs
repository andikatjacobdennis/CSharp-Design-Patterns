// SupplierPrices.cs: always asks the supplier
class SupplierPrices : IPriceService
{
    private int _calls;

    public decimal GetPrice(string sku)
    {
        _calls++;
        Console.WriteLine($"  (asked the supplier for {sku})");
        return 10m + _calls; // pretend the supplier's price changes between calls
    }
}

