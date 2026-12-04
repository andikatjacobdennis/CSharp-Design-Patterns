// SingletonOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Singleton.Tests;

[TestClass]
public sealed class SingletonOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
        Loading settings from disk...
        Loading settings from disk...
        Settings page: theme set to Light
        Header: drawn in Dark
        """;

    private const string After = """
        Loading settings from disk...
        Settings page: theme set to Light
        Header: drawn in Light
        """;
}
