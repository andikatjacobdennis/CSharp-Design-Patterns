// AbstractFactoryOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace AbstractFactory.Tests;

[TestClass]
public sealed class AbstractFactoryOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    [TestMethod]
    public void Extended_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Extended, Lesson.Run("extended", "HighContrast")); // the new request

    private const string Before = """
        Settings
        [______]   light text box
        [ Save ]   dark button
        """;

    private const string After = """
        Settings
        [______]   dark text box
        [ Save ]   dark button
        """;

    private const string Extended = """
        Settings
        [______]   high contrast text box
        [ SAVE ]   high contrast button
        """;
}
