// Order.cs: an order announces that it shipped, and doesn't know who's listening
class Order(int id)
{
    public event EventHandler<OrderShippedEventArgs>? Shipped;

    public void Ship()
    {
        Console.WriteLine($"Order {id} shipped");
        Shipped?.Invoke(this, new OrderShippedEventArgs(id));
    }
}

class OrderShippedEventArgs(int orderId) : EventArgs
{
    public int OrderId => orderId;
}

