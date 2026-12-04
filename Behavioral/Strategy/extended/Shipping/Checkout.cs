// Checkout.cs: uses whichever option it's given
class Checkout(IShippingOption shipping)
{
    public decimal Total(decimal basket, decimal weightKg) => basket + shipping.Cost(weightKg);
}

