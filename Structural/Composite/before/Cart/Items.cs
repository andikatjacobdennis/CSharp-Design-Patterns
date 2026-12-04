// Items.cs: products, and bundles of products
class Product(string name, decimal price)
{
    public string Name => name;
    public decimal Price => price;
}

class Bundle(string name)
{
    public string Name => name;
    public List<object> Items { get; } = [];
}

