// ProxyTests.cs: the stand-in loads the real photo only when someone looks, and only once
namespace Proxy.Tests;

[TestClass]
public sealed class ProxyTests
{
    [TestMethod]
    public void OpeningTheAlbum_LoadsNothing()
    {
        // The bug in the video: opening an album of six photos loaded all six.
        var album = new List<IPhoto>();
        string printed = Lesson.Capture(() =>
        {
            for (int i = 1; i <= 6; i++)
                album.Add(new LazyPhoto($"beach-{i}.jpg"));
        });

        Assert.AreEqual("", printed);
        Assert.AreEqual("beach-6.jpg", album[5].Name);
    }

    [TestMethod]
    public void FirstLook_LoadsThePhoto_ThenShowsIt()
    {
        IPhoto photo = new LazyPhoto("beach-1.jpg");

        Assert.AreEqual("  Loading full-size beach-1.jpg...\n  Showing beach-1.jpg", Lesson.Capture(photo.Show));
    }

    [TestMethod]
    public void SecondLook_DoesNotLoadAgain()
    {
        IPhoto photo = new LazyPhoto("beach-1.jpg");
        Lesson.Capture(photo.Show);

        Assert.AreEqual("  Showing beach-1.jpg", Lesson.Capture(photo.Show));
    }
}
