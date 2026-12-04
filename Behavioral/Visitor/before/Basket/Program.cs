// Program.cs: tax and shipping, each with its own type checks
List<Item> basket = [new Book("Novel", 10m), new Food("Coffee", 6m), new Speaker("Speaker", 50m, 1.5m)];

foreach (var item in basket)
    Console.WriteLine($"{item.Name,-8} tax {Tax(item),5:0.00}   shipping {Shipping(item),5:0.00}");

static decimal Tax(Item item) => item switch
{
    Book => 0m,
    Food food => food.Price * 0.05m,
    Speaker speaker => speaker.Price * 0.20m,
    _ => 0m,
};

static decimal Shipping(Item item) => item switch
{
    Book => 1.00m,
    Food => 2.00m,
    _ => 0m,
};

