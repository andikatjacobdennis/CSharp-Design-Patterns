// ChainOfResponsibilityTests.cs: each approver handles what it can, and passes the rest along the chain
namespace ChainOfResponsibility.Tests;

[TestClass]
public sealed class ChainOfResponsibilityTests
{
    [TestMethod]
    [DataRow(400, "the team lead")]
    [DataRow(1_000, "the team lead")]
    [DataRow(1_001, "the manager")]
    [DataRow(5_000, "the manager")]
    [DataRow(5_001, "finance")]
    [DataRow(10_000, "finance")]
    [DataRow(10_001, "the director")]
    [DataRow(20_000, "the director")]
    [DataRow(20_001, "the board")]
    [DataRow(50_000, "the board")]
    public void EachAmount_IsApprovedByTheRightPerson(int amount, string approver)
    {
        // The bug in the video: a 50,000 expense was approved by the director, not the board.
        string printed = Lesson.Capture(() => Chain().Approve(amount));

        Assert.EndsWith($": approved by {approver}", printed);
    }

    [TestMethod]
    public void AnAmountNobodyCanApprove_SaysSo()
    {
        var approvals = new TeamLead();
        approvals.Then(new Manager());

        Assert.AreEqual("   9,000: nobody can approve this", Lesson.Capture(() => approvals.Approve(9_000)));
    }

    [TestMethod]
    public void Then_ReturnsTheNextLink()
    {
        var manager = new Manager();

        Assert.AreSame(manager, new TeamLead().Then(manager));
    }

    private static Approver Chain()
    {
        var approvals = new TeamLead();
        approvals.Then(new Manager()).Then(new Finance()).Then(new Director()).Then(new Board());
        return approvals;
    }
}
