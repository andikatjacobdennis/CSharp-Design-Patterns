// MementoTests.cs: the editor saves its whole state in a snapshot only it can open, and restores all of it
namespace Memento.Tests;

[TestClass]
public sealed class MementoTests
{
    [TestMethod]
    public void Restore_PutsBackTheTextTheCursorAndTheSelection()
    {
        var editor = new Editor();
        editor.Type("Hello");
        editor.SelectBack(5);
        ISnapshot saved = editor.Save();
        editor.Type("Goodbye");
        Assert.AreEqual("\"Goodbye\" (cursor at 7)", editor.ToString());

        editor.Restore(saved);
        Assert.AreEqual("\"Hello\" (cursor at 5, \"Hello\" selected)", editor.ToString());
    }

    [TestMethod]
    public void AfterRestoring_TypingStillWorks()
    {
        // The bug in the video: the restored cursor was past the end, and the next key press would crash.
        var editor = new Editor();
        editor.Type("Hello");
        ISnapshot saved = editor.Save();
        editor.Type(", world");
        editor.Restore(saved);
        editor.Type("!");

        Assert.AreEqual("\"Hello!\" (cursor at 6)", editor.ToString());
    }

    [TestMethod]
    public void SelectBack_StaysInsideTheText()
    {
        var editor = new Editor();
        editor.Type("Hello");

        editor.SelectBack(99);
        Assert.AreEqual("\"Hello\" (cursor at 5, \"Hello\" selected)", editor.ToString());
        editor.SelectBack(-3);
        Assert.AreEqual("\"Hello\" (cursor at 5)", editor.ToString());
    }

    [TestMethod]
    public void ASnapshot_ShowsNothingOutsideTheEditor()
    {
        Assert.IsEmpty(typeof(ISnapshot).GetMembers());
        Assert.IsTrue(new Editor().Save().GetType().IsNestedPrivate);
    }

    [TestMethod]
    public void History_GivesBackTheLatestSnapshotFirst_ThenNothing()
    {
        var editor = new Editor();
        var history = new History();
        editor.Type("one");
        history.Push(editor.Save());
        editor.Type(" two");
        history.Push(editor.Save());

        editor.Restore(history.Pop()!);
        Assert.AreEqual("\"one two\" (cursor at 7)", editor.ToString());
        editor.Restore(history.Pop()!);
        Assert.AreEqual("\"one\" (cursor at 3)", editor.ToString());
        Assert.IsNull(history.Pop());
    }
}
