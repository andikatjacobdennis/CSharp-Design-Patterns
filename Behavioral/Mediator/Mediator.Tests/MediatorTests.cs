// MediatorTests.cs: controls report to the checkout form, and the form works everything out in one place
namespace Mediator.Tests;

[TestClass]
public sealed class MediatorTests
{
    [TestMethod]
    public void Delivery_TurnsTheAddressBoxOn_AndAddsTheFee()
    {
        var form = new CheckoutForm();

        Assert.AreEqual("Customer chose delivery\n  Address box: on\n  Total: 24.99", Lesson.Capture(new DeliveryOption(form).Choose));
        Assert.AreEqual(24.99m, form.Price.Total);
    }

    [TestMethod]
    public void SwitchingToPickup_RemovesTheDeliveryFee()
    {
        // The bug in the video: after switching to pickup, the customer was still charged for delivery.
        var form = new CheckoutForm();
        Lesson.Capture(new DeliveryOption(form).Choose);

        Assert.AreEqual("Customer chose pickup\n  Address box: off\n  Total: 20.00", Lesson.Capture(new PickupOption(form).Choose));
        Assert.AreEqual(20.00m, form.Price.Total);
    }

    [TestMethod]
    public void GiftWrap_AddsItsFee_WithPickup()
    {
        var form = new CheckoutForm();
        Lesson.Capture(() =>
        {
            new PickupOption(form).Choose();
            new GiftWrapBox(form).Tick();
        });

        Assert.AreEqual(22.50m, form.Price.Total);
    }

    [TestMethod]
    public void GiftWrap_AddsItsFee_WithDelivery()
    {
        var form = new CheckoutForm();
        Lesson.Capture(() =>
        {
            new GiftWrapBox(form).Tick();
            new DeliveryOption(form).Choose();
        });

        Assert.AreEqual(27.49m, form.Price.Total);
    }
}
