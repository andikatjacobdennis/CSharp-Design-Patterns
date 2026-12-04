// Services.cs: subscribers, each reacting in its own way
class EmailService
{
    public void OnShipped(object? sender, OrderShippedEventArgs e) =>
        Console.WriteLine($"  Email: order {e.OrderId} is on its way");
}

class AnalyticsService
{
    public void OnShipped(object? sender, OrderShippedEventArgs e) =>
        Console.WriteLine($"  Analytics: shipment of {e.OrderId} recorded");
}

class LoyaltyService
{
    public void OnShipped(object? sender, OrderShippedEventArgs e) =>
        Console.WriteLine($"  Loyalty: 50 points added for order {e.OrderId}");
}

