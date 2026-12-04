// Expressions.cs: the language, one class for each rule
interface IExpression
{
    int Interpret();
    string Show();
}

record Number(int Value) : IExpression
{
    public int Interpret() => Value;
    public string Show() => Value.ToString();
}

record Add(IExpression Left, IExpression Right) : IExpression
{
    public int Interpret() => Left.Interpret() + Right.Interpret();
    public string Show() => $"({Left.Show()} + {Right.Show()})";
}

record Multiply(IExpression Left, IExpression Right) : IExpression
{
    public int Interpret() => Left.Interpret() * Right.Interpret();
    public string Show() => $"({Left.Show()} * {Right.Show()})";
}

