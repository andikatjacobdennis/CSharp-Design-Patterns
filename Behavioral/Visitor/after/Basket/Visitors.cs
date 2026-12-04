// Visitors.cs: one class for each operation, one method for each kind of item
class TaxVisitor : IItemVisitor<decimal>
{
    public decimal Visit(Book book) => 0m;
    public decimal Visit(Food food) => food.Price * 0.05m;
    public decimal Visit(Speaker speaker) => speaker.Price * 0.20m;
}

class ShippingVisitor : IItemVisitor<decimal>
{
    public decimal Visit(Book book) => 1.00m;
    public decimal Visit(Food food) => 2.00m;
    public decimal Visit(Speaker speaker) => 3.00m + 2.00m * speaker.WeightKg;
}

class LabelVisitor : IItemVisitor<string>
{
    public string Visit(Book book) => "Flat envelope";
    public string Visit(Food food) => "Keep dry";
    public string Visit(Speaker speaker) => "Fragile";
}

