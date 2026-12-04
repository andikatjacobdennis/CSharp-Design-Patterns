// Order.cs: shipping an order tells everyone directly
class Order(int id)
{
    private readonly EmailService _email = new();
    private readonly AnalyticsService _analytics = new();

    public void Ship()
    {
        Console.WriteLine($"Order {id} shipped");
        _email.SendShipped(id);
        _analytics.Track(id);
    }
}

