// StateTests.cs: each status allows only what makes sense, and refuses everything else
namespace State.Tests;

[TestClass]
public sealed class StateTests
{
    [TestMethod]
    public void AnOrder_GoesFromPendingToDelivered()
    {
        var order = new Order();
        Assert.AreEqual("Pending", order.Status);
        order.Pay();
        Assert.AreEqual("Paid", order.Status);
        order.Ship();
        Assert.AreEqual("Shipped", order.Status);
        order.Deliver();
        Assert.AreEqual("Delivered", order.Status);
    }

    [TestMethod]
    public void CancellingAShippedOrder_IsRefused()
    {
        // The bug in the video: a customer cancelled an order on the delivery van, and was refunded.
        var order = new Order();
        order.Pay();
        order.Ship();

        Assert.AreEqual("  Can't cancel: the order is Shipped", Lesson.Capture(order.Cancel));
        Assert.AreEqual("Shipped", order.Status);
    }

    [TestMethod]
    public void CancellingAPaidOrder_RefundsIt()
    {
        var order = new Order();
        order.Pay();

        Assert.AreEqual("  Cancelled, refund issued", Lesson.Capture(order.Cancel));
        Assert.AreEqual("Cancelled", order.Status);
    }

    [TestMethod]
    public void CancellingAPendingOrder_NeedsNoRefund()
    {
        var order = new Order();

        Assert.AreEqual("", Lesson.Capture(order.Cancel));
        Assert.AreEqual("Cancelled", order.Status);
    }

    [TestMethod]
    public void Delivering_IsAllowedOnlyOnceShipped()
    {
        var order = new Order();
        order.Pay();

        Assert.AreEqual("  Can't deliver: the order is Paid", Lesson.Capture(order.Deliver));
        Assert.AreEqual("Paid", order.Status);
    }

    [TestMethod]
    public void ACancelledOrder_RefusesEverything()
    {
        var order = new Order();
        order.Cancel();

        Assert.AreEqual(
            "  Can't pay: the order is Cancelled\n  Can't ship: the order is Cancelled\n  Can't deliver: the order is Cancelled\n  Can't cancel: the order is Cancelled",
            Lesson.Capture(() => { order.Pay(); order.Ship(); order.Deliver(); order.Cancel(); }));
    }
}
