// FacadeOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Facade.Tests;

[TestClass]
public sealed class FacadeOutputTests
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
        Web shop orders PEN-2
          Inventory: reserved PEN-2
          Payments: charged 3.50
          Shipping: courier booked for PEN-2
          Emails: confirmation sent for PEN-2
        Mobile app orders MUG-1
          Payments: charged 8.00
          Inventory: MUG-1 is out of stock
        """;

    private const string After = """
        Web shop orders PEN-2
          Inventory: reserved PEN-2
          Payments: charged 3.50
          Shipping: courier booked for PEN-2
          Emails: confirmation sent for PEN-2
        Mobile app orders MUG-1
          Inventory: MUG-1 is out of stock
        """;

    private const string Extended = """
        Web shop orders PEN-2
          Inventory: reserved PEN-2
          Payments: charged 3.50
          Shipping: courier booked for PEN-2
          Emails: confirmation sent for PEN-2
        Mobile app orders MUG-1
          Inventory: MUG-1 is out of stock
        Web shop orders PEN-2 for 5,000
          Fraud check: 5000.00 held for review
        """;
}
