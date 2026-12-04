// StateOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace State.Tests;

[TestClass]
public sealed class StateOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
        Status: Shipped
          Cancelled, refund issued
        Status: Cancelled
        """;

    private const string After = """
        Status: Shipped
          Can't cancel: the order is Shipped
        Status: Shipped
        Status: Delivered
        """;
}
