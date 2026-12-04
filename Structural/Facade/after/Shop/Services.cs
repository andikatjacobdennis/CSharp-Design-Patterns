// Services.cs: the parts of placing an order (unchanged)
class Inventory
{
    private readonly Dictionary<string, int> _stock = new() { ["MUG-1"] = 0, ["PEN-2"] = 5 };

    public bool Reserve(string sku)
    {
        if (_stock.GetValueOrDefault(sku) == 0)
        {
            Console.WriteLine($"  Inventory: {sku} is out of stock");
            return false;
        }
        _stock[sku]--;
        Console.WriteLine($"  Inventory: reserved {sku}");
        return true;
    }
}

class Payments
{
    public void Charge(decimal amount) => Console.WriteLine($"  Payments: charged {amount:0.00}");
}

class Shipping
{
    public void Book(string sku) => Console.WriteLine($"  Shipping: courier booked for {sku}");
}

class Emails
{
    public void Confirm(string sku) => Console.WriteLine($"  Emails: confirmation sent for {sku}");
}

