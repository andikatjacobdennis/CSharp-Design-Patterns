// FlyweightTests.cs: trees of one kind share one read-only type, and keep only their own position
namespace Flyweight.Tests;

[TestClass]
public sealed class FlyweightTests
{
    [TestMethod]
    public void TreeTypes_HandsOutOneSharedTypeForEachKind()
    {
        Assert.AreSame(TreeTypes.Get("Oak"), TreeTypes.Get("Oak"));
        Assert.AreNotSame(TreeTypes.Get("Oak"), TreeTypes.Get("Pine"));
        Assert.AreEqual("Pine", TreeTypes.Get("Pine").Name);
    }

    [TestMethod]
    public void AForestOf2000Trees_HoldsOnlyThreeTextures()
    {
        // The bug in the video: 2,000 trees held 2,000 texture buffers for just three pictures.
        string[] kinds = ["Oak", "Pine", "Birch"];
        var forest = new List<Tree>();
        for (int i = 0; i < 2_000; i++)
            forest.Add(new Tree(i % 50, i / 50, TreeTypes.Get(kinds[i % 3])));

        Assert.HasCount(2_000, forest);
        Assert.AreEqual(3, forest.Select(t => t.Type.Texture).Distinct().Count());
    }

    [TestMethod]
    public void Trees_KeepTheirOwnPosition_AndShareTheirType()
    {
        var a = new Tree(1, 2, TreeTypes.Get("Birch"));
        var b = new Tree(3, 4, TreeTypes.Get("Birch"));

        Assert.AreSame(a.Type, b.Type);
        Assert.AreNotEqual((a.X, a.Y), (b.X, b.Y));
    }

    [TestMethod]
    public void ATexture_Is50KB() =>
        Assert.AreEqual(50 * 1024, TreeTypes.Get("Oak").Texture.Length);
}
