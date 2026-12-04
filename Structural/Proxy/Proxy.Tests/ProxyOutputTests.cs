// ProxyOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Proxy.Tests;

[TestClass]
public sealed class ProxyOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
          Loading full-size beach-1.jpg...
          Loading full-size beach-2.jpg...
          Loading full-size beach-3.jpg...
          Loading full-size beach-4.jpg...
          Loading full-size beach-5.jpg...
          Loading full-size beach-6.jpg...
        Album open.
          Showing beach-1.jpg
        """;

    private const string After = """
        Album open.
          Loading full-size beach-1.jpg...
          Showing beach-1.jpg
          Showing beach-1.jpg
        """;
}
