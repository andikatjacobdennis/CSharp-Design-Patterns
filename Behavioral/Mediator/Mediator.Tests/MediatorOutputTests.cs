// MediatorOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Mediator.Tests;

[TestClass]
public sealed class MediatorOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
        Customer chose delivery
          Address box: on
          Total: 24.99
        Customer chose pickup
          Address box: off
        Charged at checkout: 24.99
        """;

    private const string After = """
        Customer chose delivery
          Address box: on
          Total: 24.99
        Customer chose pickup
          Address box: off
          Total: 20.00
        Customer chose gift wrap
          Address box: off
          Total: 22.50
        Charged at checkout: 22.50
        """;
}
