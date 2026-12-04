// Program.cs: the cart total
var extras = new Bundle("Extras");
extras.Items.Add(new Product("Mouse", 25m));
extras.Items.Add(new Product("Keyboard", 45m));

var office = new Bundle("Office bundle");
office.Items.Add(new Product("Laptop", 900m));
office.Items.Add(extras);

List<object> cart = [new Product("Book", 15m), office];

decimal total = 0;
foreach (var item in cart)
{
    if (item is Product product)
        total += product.Price;
    else if (item is Bundle bundle)
        foreach (var inner in bundle.Items)
            if (inner is Product innerProduct)
                total += innerProduct.Price;
}

Console.WriteLine($"Total: {total:0.00}");

