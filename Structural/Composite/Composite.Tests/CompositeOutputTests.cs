// CompositeOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Composite.Tests;

[TestClass]
public sealed class CompositeOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
        Total: 915.00
        """;

    private const string After = """
        Book              15.00
        Office bundle    970.00
        Total            985.00
        """;
}
