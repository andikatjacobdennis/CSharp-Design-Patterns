// Editor.cs: the editor now has a selection; only the editor and its State change
class Editor
{
    private string _text = "";
    private int _cursor;
    private int _selected; // how many characters before the cursor are selected

    // Typing replaces the selected text, as in any editor.
    public void Type(string words)
    {
        int start = _cursor - _selected;
        _text = _text.Remove(start, _selected).Insert(start, words);
        _cursor = start + words.Length;
        _selected = 0;
    }

    // Select up to count characters before the cursor; never negative, never past the start.
    public void SelectBack(int count) => _selected = Math.Clamp(count, 0, _cursor);

    // The memento: only the editor can see inside it.
    private sealed record State(string Text, int Cursor, int Selected) : ISnapshot;

    public ISnapshot Save() => new State(_text, _cursor, _selected);

    public void Restore(ISnapshot snapshot)
    {
        var state = (State)snapshot;
        (_text, _cursor, _selected) = (state.Text, state.Cursor, state.Selected);
    }

    public override string ToString() => _selected == 0
        ? $"\"{_text}\" (cursor at {_cursor})"
        : $"\"{_text}\" (cursor at {_cursor}, \"{_text.Substring(_cursor - _selected, _selected)}\" selected)";
}

