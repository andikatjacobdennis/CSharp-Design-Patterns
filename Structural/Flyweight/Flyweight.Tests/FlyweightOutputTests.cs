// FlyweightOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
// The heap size differs on every computer, so {number} stands for it.
namespace Flyweight.Tests;

[TestClass]
public sealed class FlyweightOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
        Trees:           2,000
        Texture buffers: 2,000
        Managed heap on this run: {number} MB
        """;

    private const string After = """
        Trees:           2,000
        Texture buffers: 3
        Managed heap on this run: {number} MB
        """;
}
