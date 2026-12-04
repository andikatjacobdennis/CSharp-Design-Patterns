// Controls.cs: controls that only report what happened to them
class PriceLabel
{
    public decimal Total { get; private set; }

    public void Show(decimal total)
    {
        Total = total;
        Console.WriteLine($"  Total: {total:0.00}");
    }
}

class AddressBox
{
    public void SetEnabled(bool on) => Console.WriteLine($"  Address box: {(on ? "on" : "off")}");
}

class DeliveryOption(CheckoutForm form)
{
    public void Choose() => form.Notify("delivery");
}

class PickupOption(CheckoutForm form)
{
    public void Choose() => form.Notify("pickup");
}

class GiftWrapBox(CheckoutForm form)
{
    public void Tick() => form.Notify("gift wrap");
}

