// Product.cs: a single thing you can buy
class Product(string name, decimal price) : ICartItem
{
    public string Name => name;
    public decimal Price => price;
}

