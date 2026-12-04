// Services.cs: things that happen when an order ships
class EmailService
{
    public void SendShipped(int orderId) => Console.WriteLine($"  Email: order {orderId} is on its way");
}

class AnalyticsService
{
    public void Track(int orderId) => Console.WriteLine($"  Analytics: shipment of {orderId} recorded");
}

