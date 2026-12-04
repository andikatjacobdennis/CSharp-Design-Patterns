// Program.cs: select a word, save, type over it, then go back
var editor = new Editor();
var history = new History();

editor.Type("Hello");
editor.SelectBack(5);
history.Push(editor.Save());
Console.WriteLine($"Saved:    {editor}");

editor.Type("Goodbye");
Console.WriteLine($"Now:      {editor}");

if (history.Pop() is { } snapshot)
    editor.Restore(snapshot);
Console.WriteLine($"Restored: {editor}");

