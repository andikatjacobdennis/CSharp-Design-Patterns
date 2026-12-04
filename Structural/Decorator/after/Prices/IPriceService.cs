// IPriceService.cs: anything that can give a price
interface IPriceService
{
    decimal GetPrice(string sku);
}

