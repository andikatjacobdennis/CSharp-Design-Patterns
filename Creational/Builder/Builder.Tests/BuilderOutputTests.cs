// BuilderOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Builder.Tests;

[TestClass]
public sealed class BuilderOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
        To: team@example.com
        Subject: March news
        Format: plain text
        Urgent: yes
        Track opens: no
        Body: <h1>Hello!</h1>
        """;

    private const string After = """
        To: team@example.com
        Subject: March news
        Format: HTML
        Urgent: no
        Track opens: no
        Body: <h1>Hello!</h1>

        To: ops@example.com (cc lead@example.com)
        Subject: Server patch tonight
        Format: plain text
        Urgent: yes
        Track opens: yes
        Body: Please log off by 10 pm.

        Not sent: An email needs a recipient.
        """;
}
