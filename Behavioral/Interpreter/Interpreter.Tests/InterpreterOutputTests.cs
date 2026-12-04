// InterpreterOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Interpreter.Tests;

[TestClass]
public sealed class InterpreterOutputTests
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
        2 + 3 * 4 = 20
        2 * 3 + 4 = 10
        """;

    private const string After = """
        2 + 3 * 4   =  14   tree: (2 + (3 * 4))
        2 * 3 + 4   =  10   tree: ((2 * 3) + 4)
        2 / 3         not understood: Unexpected '/'
        2 +           not understood: Expected a whole number.
        """;

    private const string Extended = """
        2 + 3 * 4   =  14   tree: (2 + (3 * 4))
        2 * 3 + 4   =  10   tree: ((2 * 3) + 4)
        10 - 2 - 3  =   5   tree: ((10 - 2) - 3)
        """;
}
