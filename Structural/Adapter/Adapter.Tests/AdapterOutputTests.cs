// AdapterOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Adapter.Tests;

[TestClass]
public sealed class AdapterOutputTests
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
        Order total: 49.99
        Partner charged 49 pence (GBP)
        """;

    private const string After = """
        Order total: 49.99
        Partner charged 4999 pence (GBP)
        """;

    private const string Extended = """
        Order total: 49.99
        Partner charged 4999 pence (GBP)

        Order total: 49.99
        (test) would charge 49.99
        """;
}
