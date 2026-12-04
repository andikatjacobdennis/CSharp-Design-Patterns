// Program.cs: the product page may use a saved price; checkout must not
var prices = new PriceService();

Console.WriteLine($"Product page: {prices.GetPrice("MUG-1"):0.00}");
Console.WriteLine($"Product page: {prices.GetPrice("MUG-1"):0.00}");
Console.WriteLine($"Checkout:     {prices.GetPrice("MUG-1"):0.00}");

