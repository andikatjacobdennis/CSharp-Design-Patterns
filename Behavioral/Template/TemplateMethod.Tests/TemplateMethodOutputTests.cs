// TemplateMethodOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace TemplateMethod.Tests;

[TestClass]
public sealed class TemplateMethodOutputTests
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
        CSV:
          Saved Asha, 34
          Skipped Ben: age can't be negative
        JSON:
          Saved Asha, 34
          Saved Ben, -5
        """;

    private const string After = """
        CSV:
          Saved Asha, 34
          Skipped Ben: age can't be negative
        JSON:
          Saved Asha, 34
          Skipped Ben: age can't be negative
          (JSON import logged)
        """;

    private const string Extended = """
        CSV:
          Saved Asha, 34
          Skipped Ben: age can't be negative
        JSON:
          Saved Asha, 34
          Skipped Ben: age can't be negative
          (JSON import logged)
        XML:
          Saved Asha, 34
          Skipped Ben: age can't be negative
        """;
}
