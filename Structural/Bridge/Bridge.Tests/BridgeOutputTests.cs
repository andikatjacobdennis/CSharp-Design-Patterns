// BridgeOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Bridge.Tests;

[TestClass]
public sealed class BridgeOutputTests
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
        SMS    ALERT: Order 1042 has shipped and arr...
        SMS    Reminder: Order 1042 has shipped and arrives on Friday
        """;

    private const string After = """
        SMS    ALERT: Order 1042 has shipped and arr...
        SMS    Reminder: Order 1042 has shipped and ...
        EMAIL  Reminder: Order 1042 has shipped and arrives on Friday
        """;

    private const string Extended = """
        SMS    ALERT: Order 1042 has shipped and arr...
        SMS    Reminder: Order 1042 has shipped and ...
        EMAIL  Reminder: Order 1042 has shipped and arrives on Friday
        PUSH   ALERT: Order 1042 has shipped and arrives on Friday
        """;
}
