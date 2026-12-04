// Subtract.cs: a new rule of the language
record Subtract(IExpression Left, IExpression Right) : IExpression
{
    public int Interpret() => Left.Interpret() - Right.Interpret();
    public string Show() => $"({Left.Show()} - {Right.Show()})";
}

