// ChainOfResponsibilityOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace ChainOfResponsibility.Tests;

[TestClass]
public sealed class ChainOfResponsibilityOutputTests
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
             400: approved by the team lead
           3,000: approved by the manager
          50,000: approved by the director
        """;

    private const string After = """
             400: approved by the team lead
           3,000: approved by the manager
          50,000: approved by the board
        """;

    private const string Extended = """
             400: approved by the team lead
           3,000: approved by the manager
           8,000: approved by finance
          50,000: approved by the board
        """;
}
