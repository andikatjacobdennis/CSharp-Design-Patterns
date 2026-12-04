// AdapterTests.cs: the adapter converts our decimal amounts to the partner's pence, once, in one place
using System.Globalization;

namespace Adapter.Tests;

[TestClass]
public sealed class AdapterTests
{
    [TestMethod]
    [DataRow("49.99", 4999)]
    [DataRow("0.01", 1)]
    [DataRow("10.005", 1001)]
    [DataRow("120", 12000)]
    public void Adapter_ChargesThePartnerInPence(string amount, int pence)
    {
        // The bug in the video: 49.99 cast straight to int was charged as 49 pence.
        var adapter = new PartnerPayAdapter(new PartnerPayClient());

        Assert.AreEqual($"Partner charged {pence} pence (GBP)", Lesson.Capture(() => adapter.Pay(decimal.Parse(amount, CultureInfo.InvariantCulture))));
    }

    [TestMethod]
    public void Checkout_PaysTheOrderTotal_ThroughOurInterface()
    {
        var gateway = new RecordingGateway();
        Lesson.Capture(() => new Checkout(gateway).PlaceOrder(49.99m));

        CollectionAssert.AreEqual(new[] { 49.99m }, gateway.Paid);
    }

    [TestMethod]
    public void FakeGateway_MovesNoMoney() =>
        Assert.AreEqual("(test) would charge 49.99", Lesson.Capture(() => new FakeGateway().Pay(49.99m)));

    private sealed class RecordingGateway : IPaymentGateway
    {
        public List<decimal> Paid { get; } = [];
        public void Pay(decimal amount) => Paid.Add(amount);
    }
}
