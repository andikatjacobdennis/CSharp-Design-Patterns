// VisitorOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Visitor.Tests;

[TestClass]
public sealed class VisitorOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
        Novel    tax  0.00   shipping  1.00
        Coffee   tax  0.30   shipping  2.00
        Speaker  tax 10.00   shipping  0.00
        """;

    private const string After = """
        Novel    tax  0.00   shipping  1.00   Flat envelope
        Coffee   tax  0.30   shipping  2.00   Keep dry
        Speaker  tax 10.00   shipping  6.00   Fragile
        """;
}
