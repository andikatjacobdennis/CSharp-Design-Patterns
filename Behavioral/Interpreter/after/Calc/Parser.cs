// Parser.cs: turns text into a tree (a separate job from interpreting it)
class Parser(string input)
{
    private readonly string[] _tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    private int _position;

    public IExpression Parse()
    {
        IExpression tree = ParseSum();
        if (_position < _tokens.Length)
            throw new FormatException($"Unexpected '{_tokens[_position]}'");
        return tree;
    }

    // A sum is products joined by +.
    private IExpression ParseSum()
    {
        IExpression left = ParseProduct();
        while (Peek() == "+")
        {
            _position++;
            left = new Add(left, ParseProduct());
        }
        return left;
    }

    // A product is numbers joined by *.
    private IExpression ParseProduct()
    {
        IExpression left = ParseNumber();
        while (Peek() == "*")
        {
            _position++;
            left = new Multiply(left, ParseNumber());
        }
        return left;
    }

    private IExpression ParseNumber()
    {
        if (_position >= _tokens.Length) throw new FormatException("Expected a whole number.");
        return new Number(int.Parse(_tokens[_position++]));
    }

    private string? Peek() => _position < _tokens.Length ? _tokens[_position] : null;
}

