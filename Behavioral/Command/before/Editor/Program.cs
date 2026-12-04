// Program.cs: type two words, then undo twice
var editor = new Editor();

editor.Type("Hello");
editor.Type(" world");
Console.WriteLine($"\"{editor.Text}\"");

editor.Undo();
Console.WriteLine($"\"{editor.Text}\"");

editor.Undo();
Console.WriteLine($"\"{editor.Text}\"");

