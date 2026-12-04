// PrototypeTests.cs: a copy gets its own copy of what can change, and shares what can't
namespace Prototype.Tests;

[TestClass]
public sealed class PrototypeTests
{
    [TestMethod]
    public void AddingToTheCopy_LeavesTheOriginalAlone()
    {
        // The bug in the video: a shallow copy shared the attendee list.
        var planning = new Meeting { Title = "Sprint planning", Attendees = ["Asha", "Ben"] };
        Meeting retro = planning.Clone();
        retro.Attendees.Add("Chloe");

        CollectionAssert.AreEqual(new[] { "Asha", "Ben" }, planning.Attendees);
        CollectionAssert.AreEqual(new[] { "Asha", "Ben", "Chloe" }, retro.Attendees);
    }

    [TestMethod]
    public void Clone_CopiesTheTitle()
    {
        var planning = new Meeting { Title = "Sprint planning" };
        Meeting retro = planning.Clone();
        retro.Title = "Sprint retro";

        Assert.AreEqual("Sprint planning", planning.Title);
        Assert.AreEqual("Sprint retro", retro.Title);
    }

    [TestMethod]
    public void Clone_SharesTheRoom_BecauseARoomNeverChanges()
    {
        var standup = new Meeting { Title = "Daily stand-up", Room = new Room("Room 2", 12) };

        Assert.AreSame(standup.Room, standup.Clone().Room);
    }

    [TestMethod]
    public void CopyingATemplate_LeavesTheTemplateAlone()
    {
        var template = new Meeting { Title = "Daily stand-up", Attendees = ["Whole team"], Room = new Room("Room 2", 12) };
        Meeting monday = template.Clone();
        monday.Title += " (Monday)";
        monday.Attendees.Add("Guest");

        Assert.AreEqual("Daily stand-up in Room 2: Whole team", template.ToString());
        Assert.AreEqual("Daily stand-up (Monday) in Room 2: Whole team, Guest", monday.ToString());
    }
}
