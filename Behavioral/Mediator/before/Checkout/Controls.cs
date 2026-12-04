// Controls.cs: form controls that update each other directly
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

class DeliveryOption(AddressBox address, PriceLabel price)
{
    public void Choose()
    {
        Console.WriteLine("Customer chose delivery");
        address.SetEnabled(true);
        price.Show(20.00m + 4.99m);
    }
}

class PickupOption(AddressBox address)
{
    public void Choose()
    {
        Console.WriteLine("Customer chose pickup");
        address.SetEnabled(false);
    }
}

