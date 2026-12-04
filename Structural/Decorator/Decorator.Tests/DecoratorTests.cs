// DecoratorTests.cs: caching and logging are wrappers, and each caller chooses the ones it needs
namespace Decorator.Tests;

[TestClass]
public sealed class DecoratorTests
{
    [TestMethod]
    public void CachedPrices_AsksOnlyOnceForEachSku()
    {
        var supplier = new CountingPrices();
        var cached = new CachedPrices(supplier);

        Assert.AreEqual(11m, cached.GetPrice("MUG-1"));
        Assert.AreEqual(11m, cached.GetPrice("MUG-1"));
        Assert.AreEqual(12m, cached.GetPrice("PEN-2"));
        Assert.AreEqual(2, supplier.Calls);
    }

    [TestMethod]
    public void LoggedPrices_NeverCaches_AndLogsEachLookup()
    {
        var supplier = new CountingPrices();
        var logged = new LoggedPrices(supplier);

        string log = Lesson.Capture(() => { logged.GetPrice("MUG-1"); logged.GetPrice("MUG-1"); });

        Assert.AreEqual(2, supplier.Calls);
        Assert.AreEqual("  [log] MUG-1 = 11.00\n  [log] MUG-1 = 12.00", log);
    }

    [TestMethod]
    public void Checkout_GetsTheSupplierPriceNow_EvenWhenTheProductPageCached()
    {
        // The bug in the video: checkout charged a saved price.
        IPriceService supplier = new SupplierPrices();
        IPriceService productPage = new CachedPrices(supplier);
        IPriceService checkout = new LoggedPrices(supplier);
        decimal shown = 0, charged = 0;
        Lesson.Capture(() =>
        {
            shown = productPage.GetPrice("MUG-1");
            shown = productPage.GetPrice("MUG-1");
            charged = checkout.GetPrice("MUG-1");
        });

        Assert.AreEqual(11m, shown);
        Assert.AreEqual(12m, charged);
    }

    [TestMethod]
    public void Wrappers_CanBeStacked()
    {
        var supplier = new CountingPrices();
        var page = new LoggedPrices(new CachedPrices(supplier));

        Lesson.Capture(() => { page.GetPrice("MUG-1"); page.GetPrice("MUG-1"); });

        Assert.AreEqual(1, supplier.Calls);
    }

    private sealed class CountingPrices : IPriceService
    {
        public int Calls { get; private set; }
        public decimal GetPrice(string sku) => 10m + ++Calls;
    }
}
