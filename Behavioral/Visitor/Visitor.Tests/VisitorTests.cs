// VisitorTests.cs: each operation is a visitor with one method for each kind of item
namespace Visitor.Tests;

[TestClass]
public sealed class VisitorTests
{
    private static readonly Book Novel = new("Novel", 10m);
    private static readonly Food Coffee = new("Coffee", 6m);
    private static readonly Speaker Speaker = new("Speaker", 50m, 1.5m);

    [TestMethod]
    public void Tax_IsWorkedOutForEachKind()
    {
        var tax = new TaxVisitor();

        Assert.AreEqual(0m, Novel.Accept(tax));
        Assert.AreEqual(0.30m, Coffee.Accept(tax));
        Assert.AreEqual(10.00m, Speaker.Accept(tax));
    }

    [TestMethod]
    public void Shipping_IsNotFreeForSpeakers()
    {
        // The bug in the video: tax was right, but speakers shipped free.
        var shipping = new ShippingVisitor();

        Assert.AreEqual(1.00m, Novel.Accept(shipping));
        Assert.AreEqual(2.00m, Coffee.Accept(shipping));
        Assert.AreEqual(6.00m, Speaker.Accept(shipping));
    }

    [TestMethod]
    public void Labels_AreChosenForEachKind()
    {
        var label = new LabelVisitor();

        Assert.AreEqual("Flat envelope", Novel.Accept(label));
        Assert.AreEqual("Keep dry", Coffee.Accept(label));
        Assert.AreEqual("Fragile", Speaker.Accept(label));
    }

    [TestMethod]
    public void ANewOperation_NeedsNoChangeToTheItems()
    {
        List<Item> basket = [Novel, Coffee, Speaker];

        CollectionAssert.AreEqual(new[] { "book", "food", "speaker" }, basket.Select(item => item.Accept(new KindVisitor())).ToArray());
    }

    private sealed class KindVisitor : IItemVisitor<string>
    {
        public string Visit(Book book) => "book";
        public string Visit(Food food) => "food";
        public string Visit(Speaker speaker) => "speaker";
    }
}
