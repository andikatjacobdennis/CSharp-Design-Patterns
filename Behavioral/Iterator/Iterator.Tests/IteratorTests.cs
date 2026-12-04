// IteratorTests.cs: the playlist hands out ways through its songs, never the list itself
namespace Iterator.Tests;

[TestClass]
public sealed class IteratorTests
{
    private static readonly string[] PlayOrder = ["Sunrise", "Intro", "Night drive", "Afterglow"];

    [TestMethod]
    public void Playlist_IsWalkedThroughInPlayOrder() =>
        CollectionAssert.AreEqual(PlayOrder, new Playlist().ToArray());

    [TestMethod]
    public void SortingAView_LeavesThePlayOrderAlone()
    {
        // The bug in the video: viewing the playlist A to Z changed the order it plays in.
        var playlist = new Playlist();
        string[] aToZ = playlist.Order().ToArray();

        CollectionAssert.AreEqual(new[] { "Afterglow", "Intro", "Night drive", "Sunrise" }, aToZ);
        CollectionAssert.AreEqual(PlayOrder, playlist.ToArray());
    }

    [TestMethod]
    public void Backwards_WalksTheOtherWay() =>
        CollectionAssert.AreEqual(Enumerable.Reverse(PlayOrder).ToArray(), new Playlist().Backwards().ToArray());

    [TestMethod]
    public void Add_PutsTheSongAtTheEnd()
    {
        var playlist = new Playlist();
        playlist.Add("Encore");

        Assert.AreEqual("Encore", playlist.Last());
    }

    [TestMethod]
    public void ThePlaylist_IsNotAList() =>
        Assert.IsFalse(new Playlist() is IList<string>, "A screen could sort it in place.");
}
