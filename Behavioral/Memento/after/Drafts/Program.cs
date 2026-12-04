// Program.cs: save a draft, keep typing, then go back
var editor = new Editor();
var history = new History();

editor.Type("Hello");
history.Push(editor.Save());

editor.Type(" world");
Console.WriteLine($"Now:      {editor}");

if (history.Pop() is { } snapshot)
    editor.Restore(snapshot);
Console.WriteLine($"Restored: {editor}");

editor.Type("!");
Console.WriteLine($"Typed !:  {editor}");

