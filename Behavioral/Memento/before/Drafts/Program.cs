// Program.cs: save a draft, keep typing, then go back
var editor = new Editor();
editor.Type("Hello");
string saved = editor.Text;

editor.Type(" world");
Console.WriteLine($"Now:      {editor}");

editor.Text = saved;
Console.WriteLine($"Restored: {editor}");

