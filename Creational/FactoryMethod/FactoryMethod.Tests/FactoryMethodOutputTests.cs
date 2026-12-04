// FactoryMethodOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace FactoryMethod.Tests;

[TestClass]
public sealed class FactoryMethodOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    [TestMethod]
    public void Extended_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Extended, Lesson.Run("extended", "html")); // the new request

    private const string Before = """
        Saved sales.txt:
        | Month | Sales |
        | --- | --- |
        | Jan | 120 |
        | Feb | 135 |
        """;

    private const string After = """
        Saved sales.md:
        | Month | Sales |
        | --- | --- |
        | Jan | 120 |
        | Feb | 135 |
        """;

    private const string Extended = """
        Saved sales.html:
        <table>
          <tr><td>Month</td><td>Sales</td></tr>
          <tr><td>Jan</td><td>120</td></tr>
          <tr><td>Feb</td><td>135</td></tr>
        </table>
        """;
}
