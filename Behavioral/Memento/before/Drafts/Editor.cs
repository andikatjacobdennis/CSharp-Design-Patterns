// Editor.cs: text and a cursor, both public
class Editor
{
    public string Text = "";
    public int Cursor;

    public void Type(string words)
    {
        Text = Text.Insert(Cursor, words);
        Cursor += words.Length;
    }

    public override string ToString() => $"\"{Text}\" (cursor at {Cursor})";
}

