// StrategyTests.cs: each shipping option is a class with its own price rule, and checkout uses whichever it's given
using System.Globalization;

namespace Strategy.Tests;

[TestClass]
public sealed class StrategyTests
{
    [TestMethod]
    [DataRow("standard", "4.00")]
    [DataRow("express", "10.00")]
    [DataRow("pickup", "0.00")]
    [DataRow("overnight", "18.00")]
    [DataRow("same-day", "16.00")]
    public void EachOption_HasItsOwnPrice_For2Kg(string name, string cost) =>
        Assert.AreEqual(decimal.Parse(cost, CultureInfo.InvariantCulture), Options().Single(o => o.Name == name).Cost(2m));

    [TestMethod]
    public void OnlyPickup_IsFree()
    {
        // The bug in the video: the new overnight option went live free, by accident.
        CollectionAssert.AreEqual(new[] { "pickup" }, Options().Where(o => o.Cost(2m) == 0m).Select(o => o.Name).ToArray());
    }

    [TestMethod]
    public void Checkout_AddsTheOptionsPriceToTheBasket() =>
        Assert.AreEqual(30m, new Checkout(new Express()).Total(20m, 2m));

    [TestMethod]
    public void Checkout_WorksWithAnOptionItHasNeverSeen() =>
        Assert.AreEqual(25m, new Checkout(new FlatRate()).Total(20m, 2m));

    private static IShippingOption[] Options() => [new Standard(), new Express(), new Pickup(), new Overnight(), new SameDay()];

    private sealed class FlatRate : IShippingOption
    {
        public string Name => "flat rate";
        public decimal Cost(decimal weightKg) => 5m;
    }
}
