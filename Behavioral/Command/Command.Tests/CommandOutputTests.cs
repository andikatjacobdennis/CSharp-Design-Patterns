// CommandOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Command.Tests;

[TestClass]
public sealed class CommandOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
        "Hello world"
        "Hello"
          Nothing to undo
        "Hello"
        """;

    private const string After = """
        Typed     "Hello world"
        Deleted   "Hello"
        Undo      "Hello world"
        Undo      "Hello"
        Undo      ""
          Nothing to undo
        Undo      ""

        Typed     "Hi"
        Deleted 6 ""
        Undo      "Hi"
        """;
}
