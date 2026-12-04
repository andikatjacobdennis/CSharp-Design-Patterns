// FacadeTests.cs: the order desk does the steps in the right order, every time
namespace Facade.Tests;

[TestClass]
public sealed class FacadeTests
{
    [TestMethod]
    public void AnOrderInStock_IsReservedChargedShippedAndConfirmed_InThatOrder()
    {
        OrderDesk desk = NewDesk();
        bool placed = false;
        string steps = Lesson.Capture(() => placed = desk.PlaceOrder("PEN-2", 3.50m));

        Assert.IsTrue(placed);
        Assert.AreEqual(
            "  Inventory: reserved PEN-2\n  Payments: charged 3.50\n  Shipping: courier booked for PEN-2\n  Emails: confirmation sent for PEN-2",
            steps);
    }

    [TestMethod]
    public void AnOrderOutOfStock_IsNeverCharged()
    {
        // The bug in the video: the mobile app took the money, then found the mug was out of stock.
        OrderDesk desk = NewDesk();
        bool placed = true;
        string steps = Lesson.Capture(() => placed = desk.PlaceOrder("MUG-1", 8.00m));

        Assert.IsFalse(placed);
        Assert.AreEqual("  Inventory: MUG-1 is out of stock", steps);
    }

    [TestMethod]
    public void AnOrderHeldForReview_ReservesNothing()
    {
        OrderDesk desk = NewDesk();
        string held = Lesson.Capture(() => desk.PlaceOrder("PEN-2", 5_000m));
        Assert.AreEqual("  Fraud check: 5000.00 held for review", held);

        // All five pens are still in stock.
        int placed = 0;
        Lesson.Capture(() => { for (int i = 0; i < 6; i++) if (desk.PlaceOrder("PEN-2", 3.50m)) placed++; });
        Assert.AreEqual(5, placed);
    }

    private static OrderDesk NewDesk() => new(new FraudCheck(), new Inventory(), new Payments(), new Shipping(), new Emails());
}
