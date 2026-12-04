// CommandTests.cs: every action is an object that can undo itself, and the history undoes them in turn
namespace Command.Tests;

[TestClass]
public sealed class CommandTests
{
    [TestMethod]
    public void Undo_ReversesEachCommand_LastFirst()
    {
        // The bug in the video: the second undo said there was nothing to undo.
        var document = new Document();
        var history = new History();
        history.Run(new TypeCommand(document, "Hello"));
        history.Run(new TypeCommand(document, " world"));
        history.Run(new DeleteCommand(document, 6));
        Assert.AreEqual("Hello", document.Text);

        history.Undo();
        Assert.AreEqual("Hello world", document.Text);
        history.Undo();
        Assert.AreEqual("Hello", document.Text);
        history.Undo();
        Assert.AreEqual("", document.Text);
    }

    [TestMethod]
    public void Undo_WithNothingDone_SaysSo() =>
        Assert.AreEqual("  Nothing to undo", Lesson.Capture(new History().Undo));

    [TestMethod]
    public void DeletingMoreThanThereIs_RemovesWhatsThere_AndUndoPutsBackExactlyThat()
    {
        var document = new Document();
        var history = new History();
        history.Run(new TypeCommand(document, "Hi"));
        history.Run(new DeleteCommand(document, 6));
        Assert.AreEqual("", document.Text);

        history.Undo();
        Assert.AreEqual("Hi", document.Text);
    }

    [TestMethod]
    public void OneDeleteCommandRunTwice_CanBeUndoneTwice()
    {
        var document = new Document { Text = "Hello world" };
        var history = new History();
        var delete = new DeleteCommand(document, 3);
        history.Run(delete);
        history.Run(delete);
        Assert.AreEqual("Hello", document.Text);

        history.Undo();
        Assert.AreEqual("Hello wo", document.Text);
        history.Undo();
        Assert.AreEqual("Hello world", document.Text);
    }
}
