// Editor.cs: a tiny text editor that remembers its last action
class Editor
{
    private string _lastTyped = "";

    public string Text { get; private set; } = "";

    public void Type(string words)
    {
        Text += words;
        _lastTyped = words;
    }

    public void Undo()
    {
        if (_lastTyped == "")
        {
            Console.WriteLine("  Nothing to undo");
            return;
        }
        Text = Text[..^_lastTyped.Length];
        _lastTyped = "";
    }
}

