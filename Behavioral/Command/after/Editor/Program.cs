// Program.cs: type, delete, then undo everything
var document = new Document();
var history = new History();
void Show(string what) => Console.WriteLine($"{what,-10}\"{document.Text}\"");

history.Run(new TypeCommand(document, "Hello"));
history.Run(new TypeCommand(document, " world"));
Show("Typed");

history.Run(new DeleteCommand(document, 6));
Show("Deleted");

for (int i = 0; i < 4; i++)
{
    history.Undo();
    Show("Undo");
}

// Deleting more than there is removes what's there, and undo puts back exactly that.
Console.WriteLine();
history.Run(new TypeCommand(document, "Hi"));
Show("Typed");
history.Run(new DeleteCommand(document, 6));
Show("Deleted 6");
history.Undo();
Show("Undo");

