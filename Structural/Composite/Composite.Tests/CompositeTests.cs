// CompositeTests.cs: a bundle's price is the sum of its items, at any depth
namespace Composite.Tests;

[TestClass]
public sealed class CompositeTests
{
    [TestMethod]
    public void Product_HasItsOwnPrice() =>
        Assert.AreEqual(15m, new Product("Book", 15m).Price);

    [TestMethod]
    public void Bundle_AddsUpItemsInsideBundlesInsideBundles()
    {
        // The bug in the video: the total was 70 too low, because the extras bundle inside the office bundle was missed.
        var office = new Bundle("Office bundle")
            .Add(new Product("Laptop", 900m))
            .Add(new Bundle("Extras")
                .Add(new Product("Mouse", 25m))
                .Add(new Product("Keyboard", 45m)));

        Assert.AreEqual(970m, office.Price);
    }

    [TestMethod]
    public void TheCart_TreatsProductsAndBundlesTheSame()
    {
        List<ICartItem> cart = [new Product("Book", 15m), new Bundle("Extras").Add(new Product("Mouse", 25m))];

        Assert.AreEqual(40m, cart.Sum(item => item.Price));
    }

    [TestMethod]
    public void AnEmptyBundle_IsFree() =>
        Assert.AreEqual(0m, new Bundle("Empty").Price);
}
