// Editor.cs: the editor saves and restores its own state
class Editor
{
    private string _text = "";
    private int _cursor;

    public void Type(string words)
    {
        _text = _text.Insert(_cursor, words);
        _cursor += words.Length;
    }

    // The memento: only the editor can see inside it.
    private sealed record State(string Text, int Cursor) : ISnapshot;

    public ISnapshot Save() => new State(_text, _cursor);

    public void Restore(ISnapshot snapshot)
    {
        var state = (State)snapshot;
        (_text, _cursor) = (state.Text, state.Cursor);
    }

    public override string ToString() => $"\"{_text}\" (cursor at {_cursor})";
}

