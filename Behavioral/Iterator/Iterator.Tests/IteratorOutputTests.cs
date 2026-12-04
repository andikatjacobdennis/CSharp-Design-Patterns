// IteratorOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Iterator.Tests;

[TestClass]
public sealed class IteratorOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
        Play order: Sunrise, Intro, Night drive, Afterglow
        A to Z:     Afterglow, Intro, Night drive, Sunrise
        Play order: Afterglow, Intro, Night drive, Sunrise
        """;

    private const string After = """
        Play order: Sunrise, Intro, Night drive, Afterglow
        A to Z:     Afterglow, Intro, Night drive, Sunrise
        Play order: Sunrise, Intro, Night drive, Afterglow
        Backwards:  Afterglow, Night drive, Intro, Sunrise
        """;
}
