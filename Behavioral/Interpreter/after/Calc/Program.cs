// Program.cs: parse each sum into a tree, then interpret it
foreach (string sum in new[] { "2 + 3 * 4", "2 * 3 + 4", "2 / 3", "2 +" })
{
    try
    {
        IExpression tree = new Parser(sum).Parse();
        Console.WriteLine($"{sum,-11} = {tree.Interpret(),3}   tree: {tree.Show()}");
    }
    catch (FormatException e)
    {
        Console.WriteLine($"{sum,-11}   not understood: {e.Message}");
    }
}

