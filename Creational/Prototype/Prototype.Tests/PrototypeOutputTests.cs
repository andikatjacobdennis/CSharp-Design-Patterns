// PrototypeOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Prototype.Tests;

[TestClass]
public sealed class PrototypeOutputTests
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
        Sprint planning: Asha, Ben, Chloe
        Sprint retro: Asha, Ben, Chloe
        """;

    private const string After = """
        Sprint planning in Room 1: Asha, Ben
        Sprint retro in Room 1: Asha, Ben, Chloe
        """;

    private const string Extended = """
        Sprint planning in Room 1: Asha, Ben
        Sprint retro in Room 1: Asha, Ben, Chloe

        Daily stand-up (Monday) in Room 2: Whole team, Guest
        Daily stand-up in Room 2: Whole team
        """;
}
