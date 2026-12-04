// IShippingOption.cs: one way of shipping, and its price
interface IShippingOption
{
    string Name { get; }
    decimal Cost(decimal weightKg);
}

