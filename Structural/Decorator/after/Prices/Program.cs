// Program.cs: each screen gets the wrappers it needs
IPriceService supplier = new SupplierPrices();
IPriceService productPage = new CachedPrices(supplier);
IPriceService checkout = new LoggedPrices(supplier);

Console.WriteLine($"Product page: {productPage.GetPrice("MUG-1"):0.00}");
Console.WriteLine($"Product page: {productPage.GetPrice("MUG-1"):0.00}");
Console.WriteLine($"Checkout:     {checkout.GetPrice("MUG-1"):0.00}");

