// Checkout.cs: knows only our interface
class Checkout(IPaymentGateway gateway)
{
    public void PlaceOrder(decimal total)
    {
        Console.WriteLine($"Order total: {total:0.00}");
        gateway.Pay(total);
    }
}

