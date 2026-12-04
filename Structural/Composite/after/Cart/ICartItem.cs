// ICartItem.cs: anything in the cart has a name and a price
interface ICartItem
{
    string Name { get; }
    decimal Price { get; }
}

