// ObserverTests.cs: an order announces that it shipped, and only the services that subscribed react
namespace Observer.Tests;

[TestClass]
public sealed class ObserverTests
{
    [TestMethod]
    public void Ship_TellsEverySubscriber_InTheOrderTheySubscribed()
    {
        var order = new Order(1042);
        order.Shipped += new EmailService().OnShipped;
        order.Shipped += new AnalyticsService().OnShipped;

        Assert.AreEqual(
            "Order 1042 shipped\n  Email: order 1042 is on its way\n  Analytics: shipment of 1042 recorded",
            Lesson.Capture(order.Ship));
    }

    [TestMethod]
    public void ANewSubscriber_NeedsNoChangeToOrder()
    {
        var order = new Order(7);
        order.Shipped += new LoyaltyService().OnShipped;
        order.Shipped += new InvoiceService().OnShipped;

        Assert.AreEqual(
            "Order 7 shipped\n  Loyalty: 50 points added for order 7\n  Invoices: invoice raised for order 7",
            Lesson.Capture(order.Ship));
    }

    [TestMethod]
    public void AnUnsubscribedService_HearsNothing()
    {
        var analytics = new AnalyticsService();
        var order = new Order(1043);
        order.Shipped += new EmailService().OnShipped;
        order.Shipped += analytics.OnShipped;
        order.Shipped -= analytics.OnShipped;

        Assert.AreEqual("Order 1043 shipped\n  Email: order 1043 is on its way", Lesson.Capture(order.Ship));
    }

    [TestMethod]
    public void AnOrderWithNoSubscribers_StillShips() =>
        Assert.AreEqual("Order 1 shipped", Lesson.Capture(new Order(1).Ship));

    [TestMethod]
    public void TheEvent_SaysWhichOrderShipped()
    {
        var order = new Order(55);
        int heard = 0;
        object? from = null;
        order.Shipped += (sender, e) => (from, heard) = (sender, e.OrderId);
        Lesson.Capture(order.Ship);

        Assert.AreEqual(55, heard);
        Assert.AreSame(order, from);
    }
}
