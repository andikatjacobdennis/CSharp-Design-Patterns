// Program.cs: the cart total, at any depth
var office = new Bundle("Office bundle")
    .Add(new Product("Laptop", 900m))
    .Add(new Bundle("Extras")
        .Add(new Product("Mouse", 25m))
        .Add(new Product("Keyboard", 45m)));

List<ICartItem> cart = [new Product("Book", 15m), office];

foreach (var item in cart)
    Console.WriteLine($"{item.Name,-15}{item.Price,8:0.00}");

Console.WriteLine($"{"Total",-15}{cart.Sum(item => item.Price),8:0.00}");

