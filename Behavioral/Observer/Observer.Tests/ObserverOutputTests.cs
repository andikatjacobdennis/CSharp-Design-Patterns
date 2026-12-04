// ObserverOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace Observer.Tests;

[TestClass]
public sealed class ObserverOutputTests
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
        Order 1042 shipped
          Email: order 1042 is on its way
          Analytics: shipment of 1042 recorded
        """;

    private const string After = """
        Order 1042 shipped
          Email: order 1042 is on its way
          Analytics: shipment of 1042 recorded
          Loyalty: 50 points added for order 1042

        Order 1043 shipped
          Email: order 1043 is on its way
        """;

    private const string Extended = """
        Order 1042 shipped
          Email: order 1042 is on its way
          Analytics: shipment of 1042 recorded
          Loyalty: 50 points added for order 1042
          Invoices: invoice raised for order 1042

        Order 1043 shipped
          Email: order 1043 is on its way
          Invoices: invoice raised for order 1043
        """;
}
