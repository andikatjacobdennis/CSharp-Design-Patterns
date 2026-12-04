// CheckoutForm.cs: the mediator; the one place that knows how the controls affect each other
class CheckoutForm
{
    private const decimal Basket = 20.00m, DeliveryFee = 4.99m, GiftWrapFee = 2.50m;
    private bool _delivery, _giftWrap;

    public AddressBox Address { get; } = new();
    public PriceLabel Price { get; } = new();

    public void Notify(string change)
    {
        Console.WriteLine($"Customer chose {change}");
        switch (change)
        {
            case "delivery": _delivery = true; break;
            case "pickup": _delivery = false; break;
            case "gift wrap": _giftWrap = true; break;
        }

        Address.SetEnabled(_delivery);
        Price.Show(Basket + (_delivery ? DeliveryFee : 0) + (_giftWrap ? GiftWrapFee : 0));
    }
}

