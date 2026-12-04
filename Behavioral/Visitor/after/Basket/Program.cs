// Program.cs: tax, shipping and a label for every item
List<Item> basket = [new Book("Novel", 10m), new Food("Coffee", 6m), new Speaker("Speaker", 50m, 1.5m)];
var tax = new TaxVisitor();
var shipping = new ShippingVisitor();
var label = new LabelVisitor();

foreach (var item in basket)
    Console.WriteLine($"{item.Name,-8} tax {item.Accept(tax),5:0.00}   shipping {item.Accept(shipping),5:0.00}   {item.Accept(label)}");

