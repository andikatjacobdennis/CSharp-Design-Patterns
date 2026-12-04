// Commands.cs: each command remembers what it needs to undo itself
class TypeCommand(Document document, string words) : ICommand
{
    public void Execute() => document.Text += words;
    public void Undo() => document.Text = document.Text[..^words.Length];
}

class DeleteCommand(Document document, int count) : ICommand
{
    // One saved piece for each time it runs, so running it twice can be undone twice.
    private readonly Stack<string> _removed = new();

    public void Execute()
    {
        // Like backspace at the start of a line: delete what's there, never more.
        string removed = document.Text[^Math.Min(count, document.Text.Length)..];
        _removed.Push(removed);
        document.Text = document.Text[..^removed.Length];
    }

    public void Undo() => document.Text += _removed.Pop();
}

