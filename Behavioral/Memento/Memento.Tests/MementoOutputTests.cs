// MementoOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Memento.Tests;

[TestClass]
public sealed class MementoOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    [TestMethod]
    public void Extended_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Extended, Lesson.Run("extended")); // the new request

    private const string Before = """
        Now:      "Hello world" (cursor at 11)
        Restored: "Hello" (cursor at 11)
        """;

    private const string After = """
        Now:      "Hello world" (cursor at 11)
        Restored: "Hello" (cursor at 5)
        Typed !:  "Hello!" (cursor at 6)
        """;

    private const string Extended = """
        Saved:    "Hello" (cursor at 5, "Hello" selected)
        Now:      "Goodbye" (cursor at 7)
        Restored: "Hello" (cursor at 5, "Hello" selected)
        """;
}
