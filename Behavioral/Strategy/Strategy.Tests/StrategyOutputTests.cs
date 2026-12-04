// StrategyOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Strategy.Tests;

[TestClass]
public sealed class StrategyOutputTests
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
        standard     4.00
        express     10.00
        pickup       0.00
        overnight    0.00
        """;

    private const string After = """
        standard     4.00   total  24.00
        express     10.00   total  30.00
        pickup       0.00   total  20.00
        overnight   18.00   total  38.00
        """;

    private const string Extended = """
        standard     4.00   total  24.00
        express     10.00   total  30.00
        pickup       0.00   total  20.00
        overnight   18.00   total  38.00
        same-day    16.00   total  36.00
        """;
}
