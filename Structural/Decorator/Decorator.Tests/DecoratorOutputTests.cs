// DecoratorOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Decorator.Tests;

[TestClass]
public sealed class DecoratorOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    private const string Before = """
          (asked the supplier for MUG-1)
        Product page: 11.00
        Product page: 11.00
        Checkout:     11.00
        """;

    private const string After = """
          (asked the supplier for MUG-1)
        Product page: 11.00
        Product page: 11.00
          (asked the supplier for MUG-1)
          [log] MUG-1 = 12.00
        Checkout:     12.00
        """;
}
