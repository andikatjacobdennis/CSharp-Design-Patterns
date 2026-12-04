// Program.cs: the options are the menu
IShippingOption[] options = [new Standard(), new Express(), new Pickup(), new Overnight(), new SameDay()];

foreach (var option in options)
{
    var checkout = new Checkout(option);
    Console.WriteLine($"{option.Name,-10} {option.Cost(2m),6:0.00}   total {checkout.Total(20m, 2m),6:0.00}");
}

