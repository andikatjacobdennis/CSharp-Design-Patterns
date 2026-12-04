// Bundle.cs: an item made of other items, at any depth
class Bundle(string name) : ICartItem
{
    private readonly List<ICartItem> _items = [];

    public string Name => name;
    public decimal Price => _items.Sum(item => item.Price);

    public Bundle Add(ICartItem item)
    {
        _items.Add(item);
        return this;
    }
}

